using System;
using System.IO;
using System.Reflection;
using System.Text.Json.Serialization;

namespace ZOPZ_SNIFF.Config.Configs
{
    public class UserInfo
    {
        [JsonIgnore]
        public static readonly string ConfigurationLocation = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "ZOPZSNIFF", "Settings", "UserInfo.json");
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public bool AutoLogin { get; set; } = false;
        public bool RememberMe { get; set; } = false;
        public bool ShowDiscordRPC { get; set; } = false;
        public string Adapter { get; set; } = string.Empty;
        public string Recroomtoken { get; set; } = string.Empty;

        public string PSNToken { get; set; } = string.Empty;
        public string XboxToken { get; set; } = string.Empty;

        // Tab visibility settings
        public bool ShowFilteredGamesTab { get; set; } = true;
        public bool ShowOtherInfoTab { get; set; } = true;
        public bool ShowXboxTab { get; set; } = true;
        public bool ShowPlayStationTab { get; set; } = true;
        public bool ShowToolTab { get; set; } = true;
        public bool ShowArpSpoofingTab { get; set; } = true;

        // New settings should be added above this line
        public string UrPSN { get; set; } = string.Empty;
        public string Language { get; set; } = "en-US";
    }
}
