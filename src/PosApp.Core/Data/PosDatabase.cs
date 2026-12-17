using Microsoft.EntityFrameworkCore;

namespace PosApp.Core.Data;

public static class PosDatabase
{
    // %LocalAppData%\PosApp\pos.db: one file, easy to back up or open in
    // a tool like DB Browser for SQLite.
    public static string DefaultPath { get; } = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "PosApp", "pos.db");

    public static PosDbContext Open(string? path = null)
    {
        path ??= DefaultPath;
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);

        var options = new DbContextOptionsBuilder<PosDbContext>()
            .UseSqlite($"Data Source={path}")
            .Options;
        return new PosDbContext(options);
    }

    // Creates the tables on first run and fills an empty database with a
    // demo menu so the app is usable straight away.
    public static void Initialise(PosDbContext db)
    {
        db.Database.EnsureCreated();
        if (!db.Staff.Any())
            DemoData.Seed(db);
    }
}
