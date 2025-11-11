using System.Text.Json.Serialization;

namespace ZOPZ_SNIFF.Json.Xbox
{
    public class Properties
    {
        [JsonPropertyName("custom")]
        public CustomProperties Custom { get; set; } = new CustomProperties();

        [JsonPropertyName("system")]
        public SystemProperties System { get; set; } = new SystemProperties();
    }
}
