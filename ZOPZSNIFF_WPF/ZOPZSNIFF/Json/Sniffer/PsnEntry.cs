using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace ZOPZ_SNIFF.Json.Sniffer
{
    [Obfuscation(Exclude = true)]
    public class PsnEntry
    {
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
