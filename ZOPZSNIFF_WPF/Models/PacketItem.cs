using System;

namespace ZOPZSNIFF_WPF.Models
{
    public class PacketItem
    {
        public DateTime Timestamp { get; set; }
        public string Source { get; set; } = string.Empty;
        public string Destination { get; set; } = string.Empty;
        public string Protocol { get; set; } = string.Empty;
        public int Length { get; set; }
        public string RawDetail { get; set; } = string.Empty;
    }
}


