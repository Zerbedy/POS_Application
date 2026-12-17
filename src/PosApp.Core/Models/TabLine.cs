namespace PosApp.Core.Models;

public class TabLine
{
    public int Id { get; set; }
    public int TabId { get; set; }
    public Tab? Tab { get; set; }

    public int ProductId { get; set; }
    public Product? Product { get; set; }

    // Copied from the product when sold, so later price or name changes
    // don't rewrite history.
    public string ProductName { get; set; } = "";
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; } = 1;

    public int AddedById { get; set; }
    public Staff? AddedBy { get; set; }
    public DateTime AddedAt { get; set; }

    // Voided lines stay in the database so the audit trail is complete.
    public int? VoidedById { get; set; }
    public Staff? VoidedBy { get; set; }
    public DateTime? VoidedAt { get; set; }
    public string? VoidReason { get; set; }

    public bool IsVoided => VoidedAt is not null;
    public decimal LineTotal => UnitPrice * Quantity;
}
