using PosApp.Core.Models;

namespace PosApp.Core.Security;

public static class PinRules
{
    public const int StaffMinLength = 4;
    public const int AdminMinLength = 6;
    public const int MaxLength = 8;

    public static int MinLengthFor(StaffRole role) =>
        role == StaffRole.Admin ? AdminMinLength : StaffMinLength;

    // Returns a message to show the user, or null if the PIN is acceptable.
    public static string? Check(string pin, StaffRole role)
    {
        var min = MinLengthFor(role);
        if (pin.Length < min || pin.Length > MaxLength || !pin.All(char.IsAsciiDigit))
            return $"PIN must be {min} to {MaxLength} digits.";

        if (IsEasyToGuess(pin))
            return "PIN is too easy to guess. Avoid repeated digits and runs like 1234.";

        return null;
    }

    // All one digit (1111), or a straight run up or down (123456, 9876).
    private static bool IsEasyToGuess(string pin)
    {
        if (pin.Distinct().Count() == 1)
            return true;

        var steps = pin.Zip(pin.Skip(1), (a, b) => b - a).Distinct().ToList();
        return steps is [1] or [-1];
    }
}
