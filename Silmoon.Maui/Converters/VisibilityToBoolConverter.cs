using Silmoon.Extensions;
using System.Globalization;

namespace Silmoon.Maui.Converters
{
    /// <summary>
    /// 用于 VisualElement.IsVisible。ConverterParameter 为 true 时反转可见性。
    /// </summary>
    public class VisibilityToBoolConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            bool visible = value is true;
            bool invert = (parameter as string).ToBool();
            return visible != invert;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => Convert(value, targetType, parameter, culture);
    }
}
