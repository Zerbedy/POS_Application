using System.Windows;
using PosApp.Core.Data;

namespace PosApp;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

#if DEBUG
        // Development: separate database with the demo menu and known PINs.
        using var db = PosDatabase.Open(PosDatabase.DevelopmentPath);
        PosDatabase.Initialise(db, seedDemoData: true);
#else
        // Release: real database, starts empty; first-run setup creates the admin.
        using var db = PosDatabase.Open(PosDatabase.DefaultPath);
        PosDatabase.Initialise(db, seedDemoData: false);
#endif
    }
}
