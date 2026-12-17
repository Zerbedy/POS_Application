namespace PosApp.Core.Models;

public enum PaymentMethod
{
    Cash,
    Card
}

public class Payment
{
    public int Id { get; set; }
    public int TabId { get; set; }
    public Tab? Tab { get; set; }

    public PaymentMethod Method { get; set; }

    // The amount applied to the tab. Change given back is not included.
    public decimal Amount { get; set; }

    public int TakenById { get; set; }
    public Staff? TakenBy { get; set; }
    public DateTime TakenAt { get; set; }
}
