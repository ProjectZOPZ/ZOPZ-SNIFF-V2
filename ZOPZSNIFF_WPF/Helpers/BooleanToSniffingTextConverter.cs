using System;
using System.Globalization;
using System.Windows.Data;

namespace ZOPZSNIFF_WPF.Helpers
{
    public class BooleanToSniffingTextConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool isSniffing)
            {
                return isSniffing ? "Stop Sniffing" : "Start Sniffing";
            }
            return "Start Sniffing";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}

