using System.Windows;
using System.Windows.Input;

namespace PosApp;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    // Stops the whole window bouncing when a touch scroll hits the end of a list.
    private void OnManipulationBoundaryFeedback(object? sender, ManipulationBoundaryFeedbackEventArgs e) =>
        e.Handled = true;
}
