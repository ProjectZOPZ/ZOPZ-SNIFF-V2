namespace ZOPZSNIFF_WPF.Models
{
    public class PsnEntryModel
    {
        public string? Label { get; set; }
        public string? IPAddress { get; set; }
        public ushort Port { get; set; }
        public string? Country { get; set; }
        public string? State { get; set; }
        public string? City { get; set; }
        public string? ISP { get; set; }
        public int Packets { get; set; }
        public string? GameName { get; set; }
    }
}

