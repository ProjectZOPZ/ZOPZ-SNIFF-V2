using System.Collections.Generic;
using System.IO;
using System.Linq;
using ZOPZ_SNIFF.Utils;

namespace ZOPZSNIFF_WPF.Services
{
    public static class FilterManager
    {
        private static readonly string ConfigPath = Path.Combine(
            System.Environment.GetFolderPath(System.Environment.SpecialFolder.ApplicationData),
            "ZOPZSNIFF", "Settings", "FilterManager.json");

        private static HashSet<ushort> _blockedPorts = new();
        private static HashSet<string> _blockedISPs = new();

        public static HashSet<ushort> BlockedPorts => _blockedPorts;
        public static HashSet<string> BlockedISPs => _blockedISPs;

        static FilterManager()
        {
            Load();
        }

        public static void Load()
        {
            if (File.Exists(ConfigPath))
            {
                try
                {
                    string json = File.ReadAllText(ConfigPath);
                    var data = JsonHandler.Deserialize<FilterManagerData>(json);
                    if (data != null)
                    {
                        _blockedPorts = new HashSet<ushort>(data.BlockedPorts ?? new List<ushort>());
                        _blockedISPs = new HashSet<string>(data.BlockedISPs ?? new List<string>());
                    }
                }
                catch { }
            }
        }

        public static void Save()
        {
            try
            {
                var data = new FilterManagerData
                {
                    BlockedPorts = _blockedPorts.ToList(),
                    BlockedISPs = _blockedISPs.ToList()
                };
                string json = JsonHandler.Serialize(data);
                Directory.CreateDirectory(Path.GetDirectoryName(ConfigPath)!);
                File.WriteAllText(ConfigPath, json);
            }
            catch { }
        }

        public static void AddPort(ushort port)
        {
            _blockedPorts.Add(port);
            Save();
        }

        public static void RemovePort(ushort port)
        {
            _blockedPorts.Remove(port);
            Save();
        }

        public static void AddISP(string isp)
        {
            _blockedISPs.Add(isp.ToLower());
            Save();
        }

        public static void RemoveISP(string isp)
        {
            _blockedISPs.Remove(isp.ToLower());
            Save();
        }

        private class FilterManagerData
        {
            public List<ushort>? BlockedPorts { get; set; }
            public List<string>? BlockedISPs { get; set; }
        }
    }
}

