namespace PosApp.Core.Models;

public enum StaffRole
{
    Bartender,
    Manager,

    // Owner-level access: staff, menu, settings and all data.
    Admin
}

public class Staff
{
    public int Id { get; set; }
    public string Name { get; set; } = "";

    // Salted hash, never the PIN itself. See PinHasher.
    public string PinHash { get; set; } = "";

    public StaffRole Role { get; set; }
    public bool IsActive { get; set; } = true;
}
