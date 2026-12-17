using CommunityToolkit.Mvvm.ComponentModel;
using PosApp.Core.Models;

namespace PosApp.ViewModels;

// An open tab as shown in the left-hand list.
public partial class TabItemViewModel(Tab tab) : ObservableObject
{
    public Tab Tab { get; } = tab;

    public string Name => Tab.Name;

    public string Summary
    {
        get
        {
            var items = Tab.Lines.Where(l => !l.IsVoided).Sum(l => l.Quantity);
            return $"{Tab.Total:C} · {items} item{(items == 1 ? "" : "s")}";
        }
    }

    // Call after the tab changes, so the list shows the new total.
    public void Refresh() => OnPropertyChanged(nameof(Summary));
}
