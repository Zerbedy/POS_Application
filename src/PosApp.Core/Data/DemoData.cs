using PosApp.Core.Models;
using PosApp.Core.Security;

namespace PosApp.Core.Data;

// Development builds only. These PINs are public (they're in the source),
// which is why they skip PinRules and why release builds never seed them.
public static class DemoData
{
    public const string AdminPin = "000000";
    public const string ManagerPin = "1234";
    public const string BartenderPin = "1111";

    public static void Seed(PosDbContext db)
    {
        db.Staff.AddRange(
            new Staff { Name = "Admin", Role = StaffRole.Admin, PinHash = PinHasher.Hash(AdminPin) },
            new Staff { Name = "Manager", Role = StaffRole.Manager, PinHash = PinHasher.Hash(ManagerPin) },
            new Staff { Name = "Sam", Role = StaffRole.Bartender, PinHash = PinHasher.Hash(BartenderPin) });

        db.Categories.AddRange(
            Category("Beer", "#E8A33B", 1,
                ("Draught Lager", 38m), ("Draught Pale Ale", 45m), ("Bottled Lager", 35m), ("Craft IPA", 55m)),
            Category("Cider", "#8BC34A", 2,
                ("Apple Cider", 40m), ("Dry Cider", 40m)),
            Category("Spirits", "#5C6BC0", 3,
                ("Vodka", 30m), ("Gin", 35m), ("Rum", 32m), ("Whiskey", 38m), ("Tequila", 30m)),
            Category("Wine", "#AD1457", 4,
                ("House Red", 55m), ("House White", 55m), ("Rosé", 55m), ("Sparkling", 70m)),
            Category("Soft Drinks", "#26A69A", 5,
                ("Cola", 25m), ("Lemonade", 25m), ("Tonic", 22m), ("Still Water", 20m), ("Sparkling Water", 22m)),
            Category("Food", "#EF6C00", 6,
                ("Chips", 45m), ("Nachos", 85m), ("Burger", 120m), ("Wings", 95m)));

        db.SaveChanges();
    }

    private static Category Category(string name, string colour, int sortOrder, params (string Name, decimal Price)[] products) =>
        new()
        {
            Name = name,
            Colour = colour,
            SortOrder = sortOrder,
            Products = products
                .Select((p, i) => new Product { Name = p.Name, Price = p.Price, SortOrder = i + 1 })
                .ToList()
        };
}
