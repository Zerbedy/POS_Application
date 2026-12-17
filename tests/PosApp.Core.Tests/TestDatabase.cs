using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using PosApp.Core.Data;

namespace PosApp.Core.Tests;

// A fresh in-memory SQLite database seeded with the demo menu. The
// connection must stay open for the in-memory database to exist.
public sealed class TestDatabase : IDisposable
{
    private readonly SqliteConnection _connection;

    public PosDbContext Db { get; }

    public TestDatabase()
    {
        _connection = new SqliteConnection("Data Source=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<PosDbContext>().UseSqlite(_connection).Options;
        Db = new PosDbContext(options);
        PosDatabase.Initialise(Db);
    }

    public void Dispose()
    {
        Db.Dispose();
        _connection.Dispose();
    }
}
