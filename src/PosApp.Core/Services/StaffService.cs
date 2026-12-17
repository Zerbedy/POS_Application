using PosApp.Core.Data;
using PosApp.Core.Models;
using PosApp.Core.Security;

namespace PosApp.Core.Services;

public enum SignInStatus
{
    Success,
    WrongPin,
    LockedOut
}

public record SignInResult(SignInStatus Status, Staff? Staff = null, TimeSpan? RetryAfter = null);

// Create one per running till: the lockout counter lives in memory.
public class StaffService(PosDbContext db, TimeProvider clock)
{
    public const int MaxFailedAttempts = 5;
    public static readonly TimeSpan LockoutDuration = TimeSpan.FromSeconds(30);

    private int _failedAttempts;
    private DateTimeOffset? _lockedUntil;

    private DateTime Now => clock.GetLocalNow().DateTime;

    // True on a fresh install: the owner has to create the first admin
    // before anyone can sign in.
    public bool NeedsSetup() => !db.Staff.Any(s => s.IsActive && s.Role == StaffRole.Admin);

    // Staff sign in with their PIN alone, so PINs must be unique.
    public SignInResult SignIn(string pin)
    {
        var now = clock.GetUtcNow();
        if (_lockedUntil is { } until && now < until)
            return new SignInResult(SignInStatus.LockedOut, RetryAfter: until - now);

        var staff = FindByPin(pin);
        if (staff is null)
        {
            _failedAttempts++;
            Audit(AuditType.SignInFailed, null, $"Failed attempt {_failedAttempts}");

            if (_failedAttempts >= MaxFailedAttempts)
            {
                _failedAttempts = 0;
                _lockedUntil = now + LockoutDuration;
                db.SaveChanges();
                return new SignInResult(SignInStatus.LockedOut, RetryAfter: LockoutDuration);
            }

            db.SaveChanges();
            return new SignInResult(SignInStatus.WrongPin);
        }

        _failedAttempts = 0;
        _lockedUntil = null;
        Audit(AuditType.SignIn, staff.Id, null);
        db.SaveChanges();
        return new SignInResult(SignInStatus.Success, staff);
    }

    public void SignOut(Staff staff)
    {
        Audit(AuditType.SignOut, staff.Id, null);
        db.SaveChanges();
    }

    // First-run only. After that, admins add staff through CreateStaff.
    public Staff CreateFirstAdmin(string name, string pin)
    {
        if (!NeedsSetup())
            throw new InvalidOperationException("An admin already exists.");

        return AddStaff(name, pin, StaffRole.Admin, createdBy: null);
    }

    public Staff CreateStaff(string name, string pin, StaffRole role, Staff createdBy)
    {
        if (createdBy.Role != StaffRole.Admin)
            throw new UnauthorizedAccessException("Only an admin can add staff.");

        return AddStaff(name, pin, role, createdBy);
    }

    private Staff AddStaff(string name, string pin, StaffRole role, Staff? createdBy)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name is required.", nameof(name));

        if (PinRules.Check(pin, role) is { } problem)
            throw new ArgumentException(problem, nameof(pin));

        if (FindByPin(pin) is not null)
            throw new ArgumentException("That PIN is already in use.", nameof(pin));

        var staff = new Staff { Name = name.Trim(), Role = role, PinHash = PinHasher.Hash(pin) };
        db.Staff.Add(staff);
        db.SaveChanges();

        Audit(AuditType.StaffCreated, createdBy?.Id ?? staff.Id, $"{staff.Name} ({role})");
        db.SaveChanges();
        return staff;
    }

    private Staff? FindByPin(string pin) =>
        db.Staff
            .Where(s => s.IsActive)
            .AsEnumerable()
            .FirstOrDefault(s => PinHasher.Verify(pin, s.PinHash));

    private void Audit(AuditType type, int? staffId, string? detail) =>
        db.AuditEvents.Add(new AuditEvent { At = Now, Type = type, StaffId = staffId, Detail = detail });
}
