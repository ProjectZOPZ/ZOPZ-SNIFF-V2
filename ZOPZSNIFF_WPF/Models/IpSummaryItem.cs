namespace ZOPZSNIFF_WPF.Models
{
    public class IpSummaryItem
    {
        public string Label { get; set; } = string.Empty;
        public string IPAddress { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
        public string State { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string ISP { get; set; } = string.Empty;
        public int Packets { get; set; }
    }
}


