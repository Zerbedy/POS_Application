using Microsoft.Extensions.Time.Testing;
using PosApp.Core.Data;
using PosApp.Core.Models;
using PosApp.Core.Services;

namespace PosApp.Core.Tests;

public class StaffServiceTests : IDisposable
{
    private readonly TestDatabase _test = new();
    private readonly FakeTimeProvider _clock = new();
    private readonly StaffService _staff;

    public StaffServiceTests() => _staff = new StaffService(_test.Db, _clock);

    public void Dispose() => _test.Dispose();

    [Fact]
    public void SignIn_with_correct_pin_returns_staff_and_records_it()
    {
        var result = _staff.SignIn(DemoData.BartenderPin);

        Assert.Equal(SignInStatus.Success, result.Status);
        Assert.Equal("Sam", result.Staff!.Name);
        Assert.Contains(_test.Db.AuditEvents, a => a.Type == AuditType.SignIn && a.StaffId == result.Staff.Id);
    }

    [Fact]
    public void SignOut_is_recorded()
    {
        var sam = _staff.SignIn(DemoData.BartenderPin).Staff!;

        _staff.SignOut(sam);

        Assert.Contains(_test.Db.AuditEvents, a => a.Type == AuditType.SignOut && a.StaffId == sam.Id);
    }

    [Fact]
    public void Dev_admin_pin_signs_in_as_admin()
    {
        var result = _staff.SignIn(DemoData.AdminPin);

        Assert.Equal(StaffRole.Admin, result.Staff?.Role);
    }

    [Fact]
    public void SignIn_with_wrong_pin_fails_and_records_the_attempt()
    {
        var result = _staff.SignIn("0000");

        Assert.Equal(SignInStatus.WrongPin, result.Status);
        Assert.Null(result.Staff);
        Assert.Contains(_test.Db.AuditEvents, a => a.Type == AuditType.SignInFailed && a.StaffId == null);
    }

    [Fact]
    public void SignIn_ignores_inactive_staff()
    {
        var sam = _test.Db.Staff.Single(s => s.Name == "Sam");
        sam.IsActive = false;
        _test.Db.SaveChanges();

        Assert.Equal(SignInStatus.WrongPin, _staff.SignIn(DemoData.BartenderPin).Status);
    }

    [Fact]
    public void Too_many_wrong_pins_locks_the_till_for_a_while()
    {
        for (var i = 1; i < StaffService.MaxFailedAttempts; i++)
            _staff.SignIn("0000");

        Assert.Equal(SignInStatus.LockedOut, _staff.SignIn("0000").Status);

        // Even the right PIN is refused during the lockout...
        Assert.Equal(SignInStatus.LockedOut, _staff.SignIn(DemoData.BartenderPin).Status);

        // ...and works once it has passed.
        _clock.Advance(StaffService.LockoutDuration);
        Assert.Equal(SignInStatus.Success, _staff.SignIn(DemoData.BartenderPin).Status);
    }

    [Fact]
    public void Fresh_install_needs_setup_until_first_admin_is_created()
    {
        using var empty = new TestDatabase(seedDemoData: false);
        var staff = new StaffService(empty.Db, _clock);

        Assert.True(staff.NeedsSetup());

        var admin = staff.CreateFirstAdmin("Owner", "260417");

        Assert.False(staff.NeedsSetup());
        Assert.Equal(StaffRole.Admin, admin.Role);
        Assert.Equal(SignInStatus.Success, staff.SignIn("260417").Status);
    }

    [Fact]
    public void First_admin_cannot_be_created_twice()
    {
        Assert.False(_staff.NeedsSetup());
        Assert.Throws<InvalidOperationException>(() => _staff.CreateFirstAdmin("Someone", "260417"));
    }

    [Theory]
    [InlineData("2604")]      // too short for an admin
    [InlineData("777777")]    // all one digit
    [InlineData("123456")]    // run up
    [InlineData("987654")]    // run down
    [InlineData("26a417")]    // not all digits
    public void Weak_or_invalid_admin_pins_are_refused(string pin)
    {
        using var empty = new TestDatabase(seedDemoData: false);
        var staff = new StaffService(empty.Db, _clock);

        Assert.Throws<ArgumentException>(() => staff.CreateFirstAdmin("Owner", pin));
    }

    [Fact]
    public void Only_an_admin_can_add_staff()
    {
        var admin = _test.Db.Staff.Single(s => s.Role == StaffRole.Admin);
        var manager = _test.Db.Staff.Single(s => s.Role == StaffRole.Manager);

        var jo = _staff.CreateStaff("Jo", "4826", StaffRole.Bartender, admin);
        Assert.Equal(StaffRole.Bartender, jo.Role);

        Assert.Throws<UnauthorizedAccessException>(
            () => _staff.CreateStaff("Kim", "5937", StaffRole.Bartender, manager));
    }

    [Fact]
    public void Pins_must_be_unique()
    {
        var admin = _test.Db.Staff.Single(s => s.Role == StaffRole.Admin);
        _staff.CreateStaff("Jo", "4826", StaffRole.Bartender, admin);

        Assert.Throws<ArgumentException>(() => _staff.CreateStaff("Kim", "4826", StaffRole.Bartender, admin));
    }
}
