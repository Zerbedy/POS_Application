using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using PosApp.ViewModels;

namespace PosApp.Views;

public partial class SignInView : UserControl
{
    private Window? _window;

    public SignInView()
    {
        InitializeComponent();

        // Listen on the whole window, so typing works whatever has focus.
        Loaded += (_, _) =>
        {
            _window = Window.GetWindow(this);
            if (_window is not null)
                _window.PreviewKeyDown += OnPreviewKeyDown;
        };
        Unloaded += (_, _) =>
        {
            if (_window is not null)
                _window.PreviewKeyDown -= OnPreviewKeyDown;
            _window = null;
        };
    }

    // A physical keyboard works too: digits, Backspace, Esc to clear, Enter to sign in.
    private void OnPreviewKeyDown(object sender, KeyEventArgs e)
    {
        if (DataContext is not SignInViewModel vm)
            return;

        var digit = e.Key switch
        {
            >= Key.D0 and <= Key.D9 => e.Key - Key.D0,
            >= Key.NumPad0 and <= Key.NumPad9 => e.Key - Key.NumPad0,
            _ => -1
        };

        if (digit >= 0)
            vm.DigitCommand.Execute(digit.ToString());
        else if (e.Key == Key.Back)
            vm.BackspaceCommand.Execute(null);
        else if (e.Key == Key.Escape)
            vm.ClearCommand.Execute(null);
        else if (e.Key == Key.Enter)
            vm.SignInCommand.Execute(null);
        else
            return;

        e.Handled = true;
    }
}
