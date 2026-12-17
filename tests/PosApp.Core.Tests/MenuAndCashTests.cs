using PosApp.Core.Services;

namespace PosApp.Core.Tests;

public class MenuAndCashTests : IDisposable
{
    private readonly TestDatabase _test = new();

    public void Dispose() => _test.Dispose();

    [Fact]
    public void Menu_is_in_display_order_and_hides_inactive_products()
    {
        var nachos = _test.Db.Products.Single(p => p.Name == "Nachos");
        nachos.IsActive = false;
        _test.Db.SaveChanges();
        _test.Db.ChangeTracker.Clear();

        var menu = new MenuService(_test.Db).GetMenu();

        Assert.Equal("Beer", menu[0].Name);
        Assert.Equal("Food", menu[^1].Name);
        Assert.DoesNotContain(menu.SelectMany(c => c.Products), p => p.Name == "Nachos");
        Assert.Equal(["Chips", "Burger", "Wings"], menu[^1].Products.Select(p => p.Name));
    }

    [Fact]
    public void Next_tab_name_counts_up_through_the_day()
    {
        var tabs = new TabService(_test.Db, TimeProvider.System);
        var sam = _test.Db.Staff.Single(s => s.Name == "Sam");

        Assert.Equal("Tab 1", tabs.NextTabName());
        tabs.OpenTab(tabs.NextTabName(), sam);
        Assert.Equal("Tab 2", tabs.NextTabName());
    }

    [Theory]
    [InlineData(95, new[] { 100, 200 })]
    [InlineData(38, new[] { 40, 50, 100 })]
    [InlineData(100, new[] { 200 })]
    [InlineData(235, new[] { 240, 250, 300 })]
    [InlineData(0, new int[0])]
    public void Cash_suggestions_are_the_next_round_amounts(int due, int[] expected)
    {
        Assert.Equal(expected.Select(e => (decimal)e), CashSuggestions.For(due));
    }
}
