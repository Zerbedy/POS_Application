namespace PosApp.Core.Models;

public enum AuditType
{
    SignIn,
    SignInFailed,
    SignOut,
    StaffCreated,
    Void,
    Discount,
    DrawerOpened,
    TabCancelled
}

// One row per sensitive action, so a manager can see who did what and when.
public class AuditEvent
{
    public int Id { get; set; }
    public DateTime At { get; set; }
    public AuditType Type { get; set; }

    // Empty only when nobody is known, e.g. a wrong PIN.
    public int? StaffId { get; set; }
    public Staff? Staff { get; set; }

    public int? TabId { get; set; }
    public decimal? Amount { get; set; }
    public string? Detail { get; set; }
}
