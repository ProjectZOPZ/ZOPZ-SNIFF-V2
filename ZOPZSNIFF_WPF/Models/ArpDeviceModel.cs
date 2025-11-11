namespace ZOPZSNIFF_WPF.Models
{
    public class ArpDeviceModel
    {
        public string? IPv4Address { get; set; }
        public string? IPv6Address { get; set; }
        public string? MacAddress { get; set; }
        public string? Vendor { get; set; }
        public string? Hostname { get; set; }
        public bool IsSpoofing { get; set; }
    }
}

