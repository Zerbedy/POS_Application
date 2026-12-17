using System.Windows;

namespace PosApp.Services;

public enum AppTheme
{
    Dark,
    Light
}

// Swaps the colour dictionary (Themes/Dark.xaml or Themes/Light.xaml) while
// the app is running. It must be the first merged dictionary in App.xaml.
public static class ThemeManager
{
    public static AppTheme Current { get; private set; } = AppTheme.Dark;

    public static void Apply(AppTheme theme)
    {
        var dictionaries = Application.Current.Resources.MergedDictionaries;
        dictionaries[0] = new ResourceDictionary
        {
            Source = new Uri($"pack://application:,,,/Themes/{theme}.xaml")
        };
        Current = theme;
    }

    public static AppTheme Toggle()
    {
        var next = Current == AppTheme.Dark ? AppTheme.Light : AppTheme.Dark;
        Apply(next);
        return next;
    }
}
