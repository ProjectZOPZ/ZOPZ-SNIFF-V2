using System.Text.Json.Serialization;

namespace ZOPZ_SNIFF.Json.Update
{
    public class VersionInfo
    {
        [JsonPropertyName("version")]
        public string Version { get; set; } = string.Empty;

        [JsonPropertyName("old")]
        public string? Old { get; set; }
    }
}

