using Silmoon.Extensions;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Silmoon.Maui.Converters
{
    public class IsNotNullOrEmptyConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is null)
                return false;
            else if (value is string str)
                return !str.IsNullOrEmpty();
            else if (value is ICollection collection)
                return (collection?.Count ?? 0) != 0;
            else if (value is Array array && array.Length > 1)
                return (array?.Length ?? 0) != 0;
            else
                return false;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
