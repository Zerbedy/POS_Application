using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PosApp.Core.Models;
using PosApp.Core.Security;
using PosApp.Core.Services;

namespace PosApp.ViewModels;

public partial class SignInViewModel(StaffService staff, Action<Staff> signedIn, string? devHint) : ObservableObject
{
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(PinDots))]
    private string _pin = "";

    [ObservableProperty]
    private string? _message;

    // Shown at the bottom of the screen in development builds only.
    public string? DevHint => devHint;

    public string PinDots => string.Join("  ", Enumerable.Repeat("●", Pin.Length));

    [RelayCommand]
    private void Digit(string digit)
    {
        if (Pin.Length < PinRules.MaxLength)
            Pin += digit;
        Message = null;
    }

    [RelayCommand]
    private void Backspace()
    {
        if (Pin.Length > 0)
            Pin = Pin[..^1];
    }

    [RelayCommand]
    private void Clear()
    {
        Pin = "";
        Message = null;
    }

    [RelayCommand]
    private void SignIn()
    {
        if (Pin.Length == 0)
            return;

        var result = staff.SignIn(Pin);
        Pin = "";

        switch (result.Status)
        {
            case SignInStatus.Success:
                signedIn(result.Staff!);
                break;
            case SignInStatus.WrongPin:
                Message = "That PIN didn't work. Try again.";
                break;
            case SignInStatus.LockedOut:
                var seconds = Math.Ceiling(result.RetryAfter!.Value.TotalSeconds);
                Message = $"Too many wrong PINs. Try again in {seconds} seconds.";
                break;
        }
    }
}
