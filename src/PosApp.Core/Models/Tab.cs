namespace PosApp.Core.Models;

public enum TabStatus
{
    Open,
    Paid,
    Cancelled
}

public class Tab
{
    public int Id { get; set; }

    // What staff call it: a table number, a customer's name, "Walk-in".
    public string Name { get; set; } = "";

    public TabStatus Status { get; set; } = TabStatus.Open;

    public int OpenedById { get; set; }
    public Staff? OpenedBy { get; set; }
    public DateTime OpenedAt { get; set; }
    public DateTime? ClosedAt { get; set; }

    public List<TabLine> Lines { get; set; } = [];
    public List<Payment> Payments { get; set; } = [];

    public decimal Total => Lines.Where(l => !l.IsVoided).Sum(l => l.LineTotal);
    public decimal AmountPaid => Payments.Sum(p => p.Amount);
    public decimal Balance => Total - AmountPaid;
}
