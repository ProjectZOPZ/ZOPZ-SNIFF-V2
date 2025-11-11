namespace ZOPZSNIFF_WPF.Models
{
    public class XboxEntryModel
    {
        public string? Gamertag { get; set; }
        public string? DisplayName { get; set; }
        public string? Xuid { get; set; }
        public string? Presence { get; set; }
        public string? IPAddress { get; set; }
        public ushort Port { get; set; }
        public string? Country { get; set; }
        public string? State { get; set; }
        public string? City { get; set; }
        public string? ISP { get; set; }
        public int Packets { get; set; }
    }
}

