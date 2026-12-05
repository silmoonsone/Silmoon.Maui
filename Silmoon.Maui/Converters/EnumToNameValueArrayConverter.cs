using Silmoon.Extensions;
using Silmoon.Models;
using System.Globalization;

namespace Silmoon.Maui.Converters
{
    /// <summary>
    /// 将枚举的所有值转换为带显示名称的选项，供下拉框绑定。
    /// </summary>
    public class EnumToNameValueArrayConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is not Enum enumValue) throw new ArgumentException("value is not Enum", nameof(value));

            var items = Enum.GetValues(enumValue.GetType()).Cast<Enum>();
            return items.Select(item => new NameValue<Enum>(item.GetDisplayName(), item)).ToArray();
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => throw new NotImplementedException();
    }
}
