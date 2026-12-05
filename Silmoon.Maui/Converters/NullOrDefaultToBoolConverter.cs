using Silmoon.Extensions;
using System.Globalization;

namespace Silmoon.Maui.Converters
{
    public class NullOrDefaultToBoolConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture) => !value.IsNullOrDefault();

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => throw new NotImplementedException();
    }
}
