using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace ZOPZ_SNIFF
{
    public static class FilterManager
    {
        private static readonly string _filePath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "ZOPZSNIFF",
            "filters.json");

        public static List<ushort> BlockedPorts { get; private set; } = new();
        public static List<string> BlockedISPs { get; private set; } = new();

        private class Filters
        {
            public List<ushort> Ports { get; set; } = new();
            public List<string> ISPs { get; set; } = new();
        }

        public static void Load()
        {
            try
            {
                if (File.Exists(_filePath))
                {
                    string json = File.ReadAllText(_filePath);
                    var filters = JsonSerializer.Deserialize<Filters>(json);
                    BlockedPorts = filters?.Ports ?? new();
                    BlockedISPs = filters?.ISPs ?? new();
                }
            }
            catch
            {
                BlockedPorts = new();
                BlockedISPs = new();
            }
        }

        public static void Save()
        {
            Directory.CreateDirectory(Path.GetDirectoryName(_filePath)!);
            var filters = new Filters { Ports = BlockedPorts, ISPs = BlockedISPs };
            string json = JsonSerializer.Serialize(filters, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(_filePath, json);
        }

        public static void AddPort(ushort port)
        {
            if (!BlockedPorts.Contains(port))
            {
                BlockedPorts.Add(port);
                Save();
            }
        }

        public static void RemovePort(ushort port)
        {
            BlockedPorts.Remove(port);
            Save();
        }

        public static void AddISP(string isp)
        {
            isp = isp.ToLower();
            if (!BlockedISPs.Contains(isp))
            {
                BlockedISPs.Add(isp);
                Save();
            }
        }

        public static void RemoveISP(string isp)
        {
            BlockedISPs.Remove(isp.ToLower());
            Save();
        }
    }
}
