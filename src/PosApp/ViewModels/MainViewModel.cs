using System.Windows.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PosApp.Core.Data;
using PosApp.Core.Models;
using PosApp.Core.Services;
using PosApp.Services;

namespace PosApp.ViewModels;

// The window: top bar (clock, theme, sign out) and whichever screen is showing.
public partial class MainViewModel : ObservableObject
{
    private readonly PosDbContext _db;
    private readonly TimeProvider _clock;
    private readonly DeviceSettings _settings;
    private readonly string? _devHint;

    // One per till, so the wrong-PIN lockout counts across sign-in attempts.
    private readonly StaffService _staff;

    [ObservableProperty]
    private ObservableObject _currentView = null!;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsSignedIn), nameof(StaffLabel))]
    private Staff? _signedInStaff;

    [ObservableProperty]
    private string _time = "";

    public MainViewModel(PosDbContext db, TimeProvider clock, DeviceSettings settings, string? devHint)
    {
        _db = db;
        _clock = clock;
        _settings = settings;
        _devHint = devHint;
        _staff = new StaffService(db, clock);

        CurrentView = CreateSignIn();

        UpdateTime();
        var timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(5) };
        timer.Tick += (_, _) => UpdateTime();
        timer.Start();
    }

    public bool IsSignedIn => SignedInStaff is not null;
    public string StaffLabel => SignedInStaff is { } s ? $"{s.Name} · {s.Role}" : "";

    [RelayCommand]
    private void SignOut()
    {
        if (SignedInStaff is { } staff)
            _staff.SignOut(staff);

        SignedInStaff = null;
        CurrentView = CreateSignIn();
    }

    [RelayCommand]
    private void ToggleTheme()
    {
        _settings.Theme = ThemeManager.Toggle();
        _settings.Save();
    }

    private SignInViewModel CreateSignIn() => new(_staff, OnSignedIn, _devHint);

    private void OnSignedIn(Staff staff)
    {
        SignedInStaff = staff;
        CurrentView = new OrderViewModel(new TabService(_db, _clock), new MenuService(_db), staff);
    }

    private void UpdateTime() => Time = _clock.GetLocalNow().ToString("ddd d MMM  HH:mm");
}
