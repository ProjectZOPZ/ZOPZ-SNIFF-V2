using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace ZOPZSNIFF_WPF.Models
{
    public class FilteredEntryModel : INotifyPropertyChanged
    {
        private ImageSource? _geoFlag;
        private ImageSource? _protectedFlag;
        private string? _label;
        private string? _filters;
        private string? _ipAddress;
        private ushort _port;
        private string? _country;
        private string? _state;
        private string? _city;
        private string? _isp;
        private int _packets;

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public ImageSource? GeoFlag
        {
            get => _geoFlag;
            set { _geoFlag = value; OnPropertyChanged(); }
        }

        public ImageSource? ProtectedFlag
        {
            get => _protectedFlag;
            set { _protectedFlag = value; OnPropertyChanged(); }
        }

        public string? Label
        {
            get => _label;
            set { _label = value; OnPropertyChanged(); }
        }

        public string? Filters
        {
            get => _filters;
            set { _filters = value; OnPropertyChanged(); }
        }

        public string? IPAddress
        {
            get => _ipAddress;
            set { _ipAddress = value; OnPropertyChanged(); }
        }

        public ushort Port
        {
            get => _port;
            set { _port = value; OnPropertyChanged(); }
        }

        public string? Country
        {
            get => _country;
            set { _country = value; OnPropertyChanged(); }
        }

        public string? State
        {
            get => _state;
            set { _state = value; OnPropertyChanged(); }
        }

        public string? City
        {
            get => _city;
            set { _city = value; OnPropertyChanged(); }
        }

        public string? ISP
        {
            get => _isp;
            set { _isp = value; OnPropertyChanged(); }
        }

        public int Packets
        {
            get => _packets;
            set { _packets = value; OnPropertyChanged(); }
        }

        public static ImageSource? ConvertFromImage(System.Drawing.Image? image)
        {
            if (image == null) return null;
            try
            {
                using var ms = new System.IO.MemoryStream();
                image.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                ms.Position = 0;
                var bitmapImage = new BitmapImage();
                bitmapImage.BeginInit();
                bitmapImage.StreamSource = ms;
                bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
                bitmapImage.EndInit();
                bitmapImage.Freeze();
                return bitmapImage;
            }
            catch
            {
                return null;
            }
        }
    }
}

