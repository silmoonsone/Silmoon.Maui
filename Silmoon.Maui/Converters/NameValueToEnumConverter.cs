using Silmoon.Extensions;
using Silmoon.Models;
using System.Globalization;

namespace Silmoon.Maui.Converters
{
    /// <summary>
    /// 在枚举值和下拉框选中的 NameValue 之间双向转换。
    /// </summary>
    public class NameValueToEnumConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is not Enum enumValue) throw new ArgumentException("value is not Enum", nameof(value));

            return new NameValue<Enum>(enumValue.GetDisplayName(), enumValue);
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is NameValue<Enum> item) return item.Value;

            var values = Enum.GetValues(targetType);
            return values.Length > 0 ? values.GetValue(0) : null;
        }
    }
}
