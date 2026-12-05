using System.Diagnostics;
using System.Globalization;

namespace Silmoon.Maui.Converters
{
    public class DebugConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            Debug.WriteLine($"DebugConverter.Convert: {value}");
            return value;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            Debug.WriteLine($"DebugConverter.ConvertBack: {value}");
            return value;
        }
    }
}
