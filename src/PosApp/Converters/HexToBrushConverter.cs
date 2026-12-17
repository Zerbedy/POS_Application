using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace PosApp.Converters;

// Turns a stored colour like "#E8A33B" into a brush. Falls back to grey if
// the value isn't a valid colour.
public class HexToBrushConverter : IValueConverter
{
    private static readonly Dictionary<string, SolidColorBrush> Cache = [];
    private static readonly SolidColorBrush Fallback = Freeze(new SolidColorBrush(Colors.Gray));

    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is not string hex)
            return Fallback;

        if (!Cache.TryGetValue(hex, out var brush))
        {
            try
            {
                brush = Freeze(new SolidColorBrush((Color)ColorConverter.ConvertFromString(hex)));
            }
            catch (FormatException)
            {
                brush = Fallback;
            }
            Cache[hex] = brush;
        }

        return brush;
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        throw new NotSupportedException();

    private static SolidColorBrush Freeze(SolidColorBrush brush)
    {
        brush.Freeze();
        return brush;
    }
}
