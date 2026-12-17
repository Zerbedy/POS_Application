using Microsoft.EntityFrameworkCore;
using PosApp.Core.Models;

namespace PosApp.Core.Data;

public class PosDbContext(DbContextOptions<PosDbContext> options) : DbContext(options)
{
    public DbSet<Staff> Staff => Set<Staff>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Tab> Tabs => Set<Tab>();
    public DbSet<TabLine> TabLines => Set<TabLine>();
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<AuditEvent> AuditEvents => Set<AuditEvent>();

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        // Store enums as words ("Card", "Void") so the database is readable
        // when opened in other tools.
        configurationBuilder.Properties<Enum>().HaveConversion<string>();
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Staff>().ToTable("Staff");

        // Sales history must survive staff and products being retired, so
        // nothing that a sale points at can be cascade-deleted.
        foreach (var fk in modelBuilder.Model.GetEntityTypes().SelectMany(e => e.GetForeignKeys()))
            fk.DeleteBehavior = DeleteBehavior.Restrict;

        modelBuilder.Entity<Tab>().HasIndex(t => t.Status);
        modelBuilder.Entity<AuditEvent>().HasIndex(a => a.At);
    }
}
