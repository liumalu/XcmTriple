using System;
using Avalonia.Data.Converters;
using Avalonia.Media;

namespace XcmTriple.App.Views.Settings;

public class BoolToColorConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, System.Globalization.CultureInfo culture)
    {
        if (value is bool isConnected)
        {
            return isConnected ? new SolidColorBrush(Color.Parse("#FF07C160")) : new SolidColorBrush(Color.Parse("#FFFF4444"));
        }
        return new SolidColorBrush(Color.Parse("#FF888888"));
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, System.Globalization.CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}