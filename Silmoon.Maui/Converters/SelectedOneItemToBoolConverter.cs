using System.Collections;
using System.Globalization;

namespace Silmoon.Maui.Converters
{
    /// <summary>
    /// 用于 CollectionView.SelectedItems，恰好选中一项时返回 true。
    /// </summary>
    public class SelectedOneItemToBoolConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is ICollection collection) return collection.Count == 1;
            return value is IEnumerable<object> items && items.Take(2).Count() == 1;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => throw new NotImplementedException();
    }
}
