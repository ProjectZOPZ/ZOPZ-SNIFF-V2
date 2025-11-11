using System.Reflection;
using System.Drawing;

namespace ZOPZ_SNIFF.Json.Sniffer
{
    [Obfuscation(Exclude = true)]
    public class UnfilteredEntry
    {
        public Image? geoflagotherinfo { get; set; }
        public Image? protectedFlagotherinfo { get; set; }
        public string? Label { get; set; }
        public string? IPAddress { get; set; }
        public ushort Port { get; set; }
        public string? Country { get; set; }
        public string? State { get; set; }
        public string? City { get; set; }
        public string? ISP { get; set; }
        public int Packets { get; set; }
    }
}
