using Microsoft.EntityFrameworkCore;

namespace PosApp.Core.Data;

public static class PosDatabase
{
    // %LocalAppData%\PosApp\pos.db: one file, easy to back up or open in
    // a tool like DB Browser for SQLite.
    public static string DefaultPath { get; } = PathFor("pos.db");

    // Development builds use their own file, so demo staff and test sales
    // never end up in a real venue's database.
    public static string DevelopmentPath { get; } = PathFor("pos-dev.db");

    public static PosDbContext Open(string path)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);

        var options = new DbContextOptionsBuilder<PosDbContext>()
            .UseSqlite($"Data Source={path}")
            .Options;
        return new PosDbContext(options);
    }

    // Creates the tables on first run. Demo data (menu, staff and a known
    // admin PIN) is only for development; a real install starts empty and
    // the owner sets up their own admin.
    public static void Initialise(PosDbContext db, bool seedDemoData)
    {
        db.Database.EnsureCreated();
        if (seedDemoData && !db.Staff.Any())
            DemoData.Seed(db);
    }

    private static string PathFor(string fileName) => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "PosApp", fileName);
}
