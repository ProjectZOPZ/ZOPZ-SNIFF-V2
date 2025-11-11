using System;
using System.Globalization;
using System.Windows.Data;

namespace ZOPZSNIFF_WPF.Helpers
{
    public class IsGreaterThanZeroConverter : IValueConverter
    {
        public static readonly IsGreaterThanZeroConverter Instance = new IsGreaterThanZeroConverter();

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is int intValue)
                return intValue > 0;
            if (value is long longValue)
                return longValue > 0;
            return false;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}

