using PosApp.Core.Data;
using PosApp.Core.Models;
using PosApp.Core.Security;

namespace PosApp.Core.Services;

public class StaffService(PosDbContext db, TimeProvider clock)
{
    // Staff sign in with their PIN alone, so PINs must be unique.
    public Staff? SignIn(string pin)
    {
        var staff = db.Staff
            .Where(s => s.IsActive)
            .AsEnumerable()
            .FirstOrDefault(s => PinHasher.Verify(pin, s.PinHash));

        if (staff is not null)
        {
            db.AuditEvents.Add(new AuditEvent
            {
                At = clock.GetLocalNow().DateTime,
                Type = AuditType.SignIn,
                StaffId = staff.Id
            });
            db.SaveChanges();
        }

        return staff;
    }
}
