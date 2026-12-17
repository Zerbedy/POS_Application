namespace PosApp.Core.Models;

public class Category
{
    public int Id { get; set; }
    public string Name { get; set; } = "";

    // Hex colour for the category's buttons, e.g. "#E8A33B".
    public string Colour { get; set; } = "#607D8B";

    public int SortOrder { get; set; }
    public bool IsActive { get; set; } = true;

    public List<Product> Products { get; set; } = [];
}
