namespace PosApp.Core.Models;

public class Product
{
    public int Id { get; set; }
    public int CategoryId { get; set; }
    public Category? Category { get; set; }

    public string Name { get; set; } = "";
    public decimal Price { get; set; }

    public int SortOrder { get; set; }

    // Products are hidden rather than deleted so old sales still point at them.
    public bool IsActive { get; set; } = true;
}
