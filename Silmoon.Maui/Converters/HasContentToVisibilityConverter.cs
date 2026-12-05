using System.Collections;
using System.Globalization;

namespace Silmoon.Maui.Converters
{
    /// <summary>
    /// 将内容转换为 VisualElement.IsVisible 使用的布尔值。
    /// </summary>
    public class HasContentToVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return value switch
            {
                null => false,
                string text => text.Length > 0,
                ICollection collection => collection.Count > 0,
                IEnumerable items => items.Cast<object>().Any(),
                _ => true,
            };
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => throw new NotImplementedException();
    }
}
