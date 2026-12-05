using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Reflection;

namespace Silmoon.Maui.Converters
{
    public class EnumDisplayConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var name = value?.ToString();
            if (name is null) return null;

            var display = value.GetType().GetField(name)?.GetCustomAttribute<DisplayAttribute>();
            return display is null ? name : display.Name;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => throw new NotImplementedException();
    }
}
