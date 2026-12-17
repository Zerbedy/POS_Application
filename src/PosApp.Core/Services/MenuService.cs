using Microsoft.EntityFrameworkCore;
using PosApp.Core.Data;
using PosApp.Core.Models;

namespace PosApp.Core.Services;

public class MenuService(PosDbContext db)
{
    // Active categories with their active products, in display order.
    public List<Category> GetMenu() =>
        db.Categories
            .Where(c => c.IsActive)
            .Include(c => c.Products.Where(p => p.IsActive).OrderBy(p => p.SortOrder))
            .OrderBy(c => c.SortOrder)
            .ToList();
}
