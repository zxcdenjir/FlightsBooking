using System;
using System.Globalization;
using Avalonia.Data.Converters;

namespace FlightsBookingX.Converters;

public class StringToClassConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is string currentClass && parameter is string targetClass)
        {
            return currentClass.Equals(targetClass, StringComparison.OrdinalIgnoreCase);
        }
        return false;
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}