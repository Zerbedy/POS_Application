using Microsoft.EntityFrameworkCore;
using PosApp.Core.Data;
using PosApp.Core.Models;

namespace PosApp.Core.Services;

public record PaymentResult(Payment Payment, decimal ChangeDue, bool TabClosed);

public class TabService(PosDbContext db, TimeProvider clock)
{
    private DateTime Now => clock.GetLocalNow().DateTime;

    public List<Tab> GetOpenTabs() =>
        db.Tabs
            .Include(t => t.Lines)
            .Include(t => t.Payments)
            .Where(t => t.Status == TabStatus.Open)
            .OrderBy(t => t.OpenedAt)
            .ToList();

    // "Tab 1", "Tab 2"... counting from the start of today.
    public string NextTabName()
    {
        var today = Now.Date;
        var openedToday = db.Tabs.Count(t => t.OpenedAt >= today);
        return $"Tab {openedToday + 1}";
    }

    public Tab OpenTab(string name, Staff staff)
    {
        var tab = new Tab { Name = name, OpenedById = staff.Id, OpenedAt = Now };
        db.Tabs.Add(tab);
        db.SaveChanges();
        return tab;
    }

    public TabLine AddItem(Tab tab, Product product, Staff staff, int quantity = 1)
    {
        EnsureOpen(tab);
        if (quantity < 1)
            throw new ArgumentOutOfRangeException(nameof(quantity), "Quantity must be at least 1.");

        var line = new TabLine
        {
            ProductId = product.Id,
            ProductName = product.Name,
            UnitPrice = product.Price,
            Quantity = quantity,
            AddedById = staff.Id,
            AddedAt = Now
        };
        tab.Lines.Add(line);
        db.SaveChanges();
        return line;
    }

    public void VoidLine(Tab tab, TabLine line, Staff staff, string reason)
    {
        EnsureOpen(tab);
        if (line.IsVoided)
            throw new InvalidOperationException("This item has already been voided.");

        line.VoidedById = staff.Id;
        line.VoidedAt = Now;
        line.VoidReason = reason;

        Audit(AuditType.Void, staff, tab, line.LineTotal, $"{line.Quantity} x {line.ProductName}: {reason}");
        db.SaveChanges();
    }

    // For cash, `tendered` is what the customer handed over and may be more
    // than the balance. Card payments must not exceed the balance.
    public PaymentResult TakePayment(Tab tab, PaymentMethod method, decimal tendered, Staff staff)
    {
        EnsureOpen(tab);
        if (tendered <= 0)
            throw new ArgumentOutOfRangeException(nameof(tendered), "Payment must be more than zero.");

        var balance = tab.Balance;
        if (method == PaymentMethod.Card && tendered > balance)
            throw new InvalidOperationException("Card payment is more than the amount owed.");

        var applied = Math.Min(tendered, balance);
        var payment = new Payment { Method = method, Amount = applied, TakenById = staff.Id, TakenAt = Now };
        tab.Payments.Add(payment);

        if (method == PaymentMethod.Cash)
            Audit(AuditType.DrawerOpened, staff, tab, tendered, "Cash payment");

        var closed = tab.Balance <= 0;
        if (closed)
        {
            tab.Status = TabStatus.Paid;
            tab.ClosedAt = Now;
        }

        db.SaveChanges();
        return new PaymentResult(payment, tendered - applied, closed);
    }

    private void Audit(AuditType type, Staff staff, Tab tab, decimal? amount, string? detail) =>
        db.AuditEvents.Add(new AuditEvent
        {
            At = Now,
            Type = type,
            StaffId = staff.Id,
            TabId = tab.Id,
            Amount = amount,
            Detail = detail
        });

    private static void EnsureOpen(Tab tab)
    {
        if (tab.Status != TabStatus.Open)
            throw new InvalidOperationException($"Tab '{tab.Name}' is {tab.Status.ToString().ToLowerInvariant()}.");
    }
}
