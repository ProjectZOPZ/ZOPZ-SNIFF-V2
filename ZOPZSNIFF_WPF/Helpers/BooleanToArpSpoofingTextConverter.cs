using System;
using System.Globalization;
using System.Windows.Data;

namespace ZOPZSNIFF_WPF.Helpers
{
    public class BooleanToArpSpoofingTextConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool isArpSpoofing)
            {
                return isArpSpoofing ? "Stop ARP Spoofing" : "Start ARP Spoofing";
            }
            return "Start ARP Spoofing";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}

