using System.Collections.ObjectModel;
using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PosApp.Core.Models;
using PosApp.Core.Services;

namespace PosApp.ViewModels;

// The main till screen: open tabs, the menu, the current tab and payment.
public partial class OrderViewModel : ObservableObject
{
    private readonly TabService _tabs;

    public OrderViewModel(TabService tabs, MenuService menu, Staff staff)
    {
        _tabs = tabs;
        Staff = staff;

        Categories = menu.GetMenu();
        SelectedCategory = Categories.FirstOrDefault();

        foreach (var tab in tabs.GetOpenTabs())
            OpenTabs.Add(new TabItemViewModel(tab));
        OpenTabs.CollectionChanged += (_, _) => OnPropertyChanged(nameof(HasOpenTabs));
    }

    public Staff Staff { get; }

    // Menu

    public List<Category> Categories { get; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Products))]
    private Category? _selectedCategory;

    public IEnumerable<Product> Products => SelectedCategory?.Products ?? [];

    // Open tabs

    public ObservableCollection<TabItemViewModel> OpenTabs { get; } = [];

    public bool HasOpenTabs => OpenTabs.Count > 0;

    [ObservableProperty]
    private TabItemViewModel? _selectedTab;

    partial void OnSelectedTabChanged(TabItemViewModel? value) => RefreshCurrentTab();

    // Current tab

    public ObservableCollection<TabLine> Lines { get; } = [];

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(StartVoidCommand))]
    private TabLine? _selectedLine;

    public bool HasTab => SelectedTab is not null;
    public decimal Total => SelectedTab?.Tab.Total ?? 0;
    public decimal AmountPaid => SelectedTab?.Tab.AmountPaid ?? 0;
    public decimal Balance => SelectedTab?.Tab.Balance ?? 0;
    public bool HasPayments => AmountPaid > 0;

    // Short message at the bottom of the screen, e.g. "Tab 3 paid by card".
    [ObservableProperty]
    private string? _notice;

    [RelayCommand]
    private void AddProduct(Product product)
    {
        // No tab selected? Tapping a product starts one, so a quick sale is two taps.
        SelectedTab ??= StartTab();
        _tabs.AddItem(SelectedTab.Tab, product, Staff);
        CurrentTabChanged();
    }

    [RelayCommand]
    private void NewTab() => SelectedTab = StartTab();

    private TabItemViewModel StartTab()
    {
        var item = new TabItemViewModel(_tabs.OpenTab(_tabs.NextTabName(), Staff));
        OpenTabs.Add(item);
        return item;
    }

    // Void

    public IReadOnlyList<string> VoidReasons { get; } =
        ["Wrong item", "Customer changed their mind", "Spilled or dropped", "Sent back"];

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsDialogOpen))]
    private bool _isVoidDialogOpen;

    [RelayCommand(CanExecute = nameof(CanVoid))]
    private void StartVoid() => IsVoidDialogOpen = true;

    private bool CanVoid() => SelectedLine is { IsVoided: false };

    [RelayCommand]
    private void ConfirmVoid(string reason)
    {
        if (SelectedTab is null || SelectedLine is null)
            return;

        _tabs.VoidLine(SelectedTab.Tab, SelectedLine, Staff, reason);
        IsVoidDialogOpen = false;
        CurrentTabChanged();
    }

    // Payment

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsDialogOpen))]
    private bool _isCashDialogOpen;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TenderedDisplay))]
    private string _tendered = "";

    public string TenderedDisplay => Tendered.Length == 0 ? "0" : Tendered;

    public string DecimalSeparator { get; } = CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator;

    [ObservableProperty]
    private List<decimal> _quickCash = [];

    // Set after a cash payment closes a tab; shows the "Change due" dialog.
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsDialogOpen), nameof(IsChangeDialogOpen))]
    private decimal? _changeDue;

    public bool IsChangeDialogOpen => ChangeDue is not null;
    public bool IsDialogOpen => IsVoidDialogOpen || IsCashDialogOpen || IsChangeDialogOpen;

    private bool CanPay() => Balance > 0;

    [RelayCommand(CanExecute = nameof(CanPay))]
    private void PayCard() => AfterPayment(_tabs.TakePayment(SelectedTab!.Tab, PaymentMethod.Card, Balance, Staff));

    [RelayCommand(CanExecute = nameof(CanPay))]
    private void PayCash()
    {
        Tendered = "";
        QuickCash = CashSuggestions.For(Balance);
        IsCashDialogOpen = true;
    }

    [RelayCommand]
    private void TenderKey(string key)
    {
        var separatorAt = Tendered.IndexOf(DecimalSeparator, StringComparison.Ordinal);
        if (key == DecimalSeparator && separatorAt >= 0)
            return;
        if (separatorAt >= 0 && Tendered.Length - separatorAt > 2)
            return; // already two decimal places
        if (Tendered.Length >= 9)
            return;

        Tendered = Tendered.Length == 0 && key == DecimalSeparator ? "0" + key : Tendered + key;
    }

    [RelayCommand]
    private void TenderBackspace()
    {
        if (Tendered.Length > 0)
            Tendered = Tendered[..^1];
    }

    [RelayCommand]
    private void TenderExact() => TakeCash(Balance);

    [RelayCommand]
    private void TenderAmount(decimal amount) => TakeCash(amount);

    [RelayCommand]
    private void ConfirmCash()
    {
        if (decimal.TryParse(Tendered, NumberStyles.Number, CultureInfo.CurrentCulture, out var amount) && amount > 0)
            TakeCash(amount);
    }

    private void TakeCash(decimal amount)
    {
        IsCashDialogOpen = false;
        AfterPayment(_tabs.TakePayment(SelectedTab!.Tab, PaymentMethod.Cash, amount, Staff));
    }

    private void AfterPayment(PaymentResult result)
    {
        if (!result.TabClosed)
        {
            CurrentTabChanged();
            ShowNotice($"{result.Payment.Amount:C} paid. {Balance:C} still to pay.");
            return;
        }

        var name = SelectedTab!.Name;
        OpenTabs.Remove(SelectedTab);
        SelectedTab = null;

        if (result.ChangeDue > 0)
            ChangeDue = result.ChangeDue;
        else
            ShowNotice($"{name} paid by {result.Payment.Method.ToString().ToLowerInvariant()}.");
    }

    [RelayCommand]
    private void Done() => ChangeDue = null;

    [RelayCommand]
    private void CloseDialogs()
    {
        IsVoidDialogOpen = false;
        IsCashDialogOpen = false;
        ChangeDue = null;
    }

    // Refreshing

    private void CurrentTabChanged()
    {
        SelectedTab?.Refresh();
        RefreshCurrentTab();
    }

    // Tab and TabLine are plain data classes, so after any change the screen
    // is told to re-read them.
    private void RefreshCurrentTab()
    {
        Lines.Clear();
        if (SelectedTab is not null)
        {
            foreach (var line in SelectedTab.Tab.Lines.OrderBy(l => l.AddedAt))
                Lines.Add(line);
        }

        SelectedLine = null;
        OnPropertyChanged(nameof(HasTab));
        OnPropertyChanged(nameof(Total));
        OnPropertyChanged(nameof(AmountPaid));
        OnPropertyChanged(nameof(Balance));
        OnPropertyChanged(nameof(HasPayments));
        PayCardCommand.NotifyCanExecuteChanged();
        PayCashCommand.NotifyCanExecuteChanged();
    }

    private async void ShowNotice(string text)
    {
        Notice = text;
        await Task.Delay(TimeSpan.FromSeconds(4));
        if (Notice == text)
            Notice = null;
    }
}
