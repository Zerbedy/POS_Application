using System.Globalization;
using System.Windows;
using System.Windows.Markup;
using System.Windows.Threading;
using PosApp.Core.Data;
using PosApp.Services;
using PosApp.ViewModels;

namespace PosApp;

public partial class App : Application
{
    private PosDbContext? _db;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        DispatcherUnhandledException += OnUnhandledException;

        // Show money and dates in the computer's regional format (WPF defaults to US English).
        // Set on the window too, so text runs inside a TextBlock inherit it.
        var language = XmlLanguage.GetLanguage(CultureInfo.CurrentCulture.IetfLanguageTag);
        FrameworkElement.LanguageProperty.OverrideMetadata(
            typeof(FrameworkElement), new FrameworkPropertyMetadata(language));

        var settings = DeviceSettings.Load();
        ThemeManager.Apply(settings.Theme);

#if DEBUG
        // Development: separate database with the demo menu and known PINs.
        _db = PosDatabase.Open(PosDatabase.DevelopmentPath);
        PosDatabase.Initialise(_db, seedDemoData: true);
        var devHint = $"Development build · Admin PIN {DemoData.AdminPin} · Bartender PIN {DemoData.BartenderPin}";
#else
        // Release: real database, starts empty; first-run setup creates the admin.
        _db = PosDatabase.Open(PosDatabase.DefaultPath);
        PosDatabase.Initialise(_db, seedDemoData: false);
        string? devHint = null;
#endif

        var window = new MainWindow
        {
            Language = language,
            DataContext = new MainViewModel(_db, TimeProvider.System, settings, devHint)
        };
        window.Show();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        _db?.Dispose();
        base.OnExit(e);
    }

    // A till must not vanish mid-service: show the problem and carry on.
    private void OnUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
    {
        MessageBox.Show(e.Exception.Message, "Something went wrong", MessageBoxButton.OK, MessageBoxImage.Warning);
        e.Handled = true;
    }
}
