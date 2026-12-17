using PosApp.Core.Models;
using PosApp.Core.Services;

namespace PosApp.Core.Tests;

public class TabServiceTests : IDisposable
{
    private readonly TestDatabase _test = new();
    private readonly TabService _tabs;
    private readonly Staff _sam;

    public TabServiceTests()
    {
        _tabs = new TabService(_test.Db, TimeProvider.System);
        _sam = _test.Db.Staff.Single(s => s.Name == "Sam");
    }

    public void Dispose() => _test.Dispose();

    private Product Product(string name) => _test.Db.Products.Single(p => p.Name == name);

    [Fact]
    public void Total_adds_up_lines_and_skips_voided_ones()
    {
        var tab = _tabs.OpenTab("Table 4", _sam);
        _tabs.AddItem(tab, Product("Draught Lager"), _sam, quantity: 2); // 76
        var burger = _tabs.AddItem(tab, Product("Burger"), _sam);        // 120

        _tabs.VoidLine(tab, burger, _sam, "Sent back");

        Assert.Equal(76m, tab.Total);
    }

    [Fact]
    public void Line_keeps_the_price_it_was_sold_at()
    {
        var tab = _tabs.OpenTab("Bar", _sam);
        var gin = Product("Gin");
        var line = _tabs.AddItem(tab, gin, _sam);

        gin.Price = 99m;
        _test.Db.SaveChanges();

        Assert.Equal(35m, line.UnitPrice);
    }

    [Fact]
    public void Void_is_recorded_against_the_staff_member()
    {
        var tab = _tabs.OpenTab("Bar", _sam);
        var line = _tabs.AddItem(tab, Product("Nachos"), _sam);

        _tabs.VoidLine(tab, line, _sam, "Wrong order");

        var audit = Assert.Single(_test.Db.AuditEvents, a => a.Type == AuditType.Void);
        Assert.Equal(_sam.Id, audit.StaffId);
        Assert.Equal(tab.Id, audit.TabId);
        Assert.Equal(85m, audit.Amount);
    }

    [Fact]
    public void Voiding_twice_is_refused()
    {
        var tab = _tabs.OpenTab("Bar", _sam);
        var line = _tabs.AddItem(tab, Product("Chips"), _sam);
        _tabs.VoidLine(tab, line, _sam, "Mistake");

        Assert.Throws<InvalidOperationException>(() => _tabs.VoidLine(tab, line, _sam, "Again"));
    }

    [Fact]
    public void Cash_payment_gives_change_closes_tab_and_logs_drawer_open()
    {
        var tab = _tabs.OpenTab("Walk-in", _sam);
        _tabs.AddItem(tab, Product("Craft IPA"), _sam); // 55

        var result = _tabs.TakePayment(tab, PaymentMethod.Cash, 100m, _sam);

        Assert.Equal(55m, result.Payment.Amount);
        Assert.Equal(45m, result.ChangeDue);
        Assert.True(result.TabClosed);
        Assert.Equal(TabStatus.Paid, tab.Status);
        Assert.Contains(_test.Db.AuditEvents, a => a.Type == AuditType.DrawerOpened && a.StaffId == _sam.Id);
    }

    [Fact]
    public void Split_payment_keeps_tab_open_until_fully_paid()
    {
        var tab = _tabs.OpenTab("Table 2", _sam);
        _tabs.AddItem(tab, Product("Wings"), _sam); // 95

        var first = _tabs.TakePayment(tab, PaymentMethod.Card, 50m, _sam);
        Assert.False(first.TabClosed);
        Assert.Equal(45m, tab.Balance);

        var second = _tabs.TakePayment(tab, PaymentMethod.Cash, 45m, _sam);
        Assert.True(second.TabClosed);
        Assert.Empty(_tabs.GetOpenTabs());
    }

    [Fact]
    public void Card_payment_over_the_balance_is_refused()
    {
        var tab = _tabs.OpenTab("Bar", _sam);
        _tabs.AddItem(tab, Product("Cola"), _sam); // 25

        Assert.Throws<InvalidOperationException>(() => _tabs.TakePayment(tab, PaymentMethod.Card, 30m, _sam));
    }

    [Fact]
    public void Paid_tab_cannot_take_more_items()
    {
        var tab = _tabs.OpenTab("Bar", _sam);
        _tabs.AddItem(tab, Product("Cola"), _sam);
        _tabs.TakePayment(tab, PaymentMethod.Card, 25m, _sam);

        Assert.Throws<InvalidOperationException>(() => _tabs.AddItem(tab, Product("Cola"), _sam));
    }
}
