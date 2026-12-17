using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace PosApp.Converters;

// Visible when the value is "truthy": true, a non-empty string, any other
// non-null object. ConverterParameter=Invert flips it.
public class VisibilityConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        var visible = value switch
        {
            bool b => b,
            string s => s.Length > 0,
            _ => value is not null
        };

        if (parameter is "Invert")
            visible = !visible;

        return visible ? Visibility.Visible : Visibility.Collapsed;
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}
