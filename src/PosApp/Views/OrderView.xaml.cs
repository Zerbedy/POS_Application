using System.Windows.Controls;
using System.Windows.Threading;
using PosApp.ViewModels;

namespace PosApp.Views;

public partial class OrderView : UserControl
{
    public OrderView()
    {
        InitializeComponent();

        // Keep the newest item in view as the tab grows. Scrolling is queued
        // until the list has finished updating; scrolling mid-update leaves
        // ghost rows behind.
        DataContextChanged += (_, e) =>
        {
            if (e.NewValue is OrderViewModel vm)
            {
                vm.Lines.CollectionChanged += (_, _) => Dispatcher.BeginInvoke(DispatcherPriority.Background, () =>
                {
                    if (vm.Lines.Count > 0)
                        LinesList.ScrollIntoView(vm.Lines[^1]);
                });
            }
        };
    }
}
