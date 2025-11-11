using System.Text.Json.Serialization;

namespace ZOPZ_SNIFF.Json.Xbox
{
    public class CustomProperties
    {
        [JsonPropertyName("hostName")]
        public string HostName { get; set; } = string.Empty;

        [JsonPropertyName("supportedConnections")]
        public List<SupportedConnection>? SupportedConnections { get; set; } = new List<SupportedConnection>();
    }

    public class SupportedConnection
    {
        [JsonPropertyName("connectionType")]
        public int ConnectionType { get; set; }

        [JsonPropertyName("hostIpAddress")]
        public string HostIpAddress { get; set; } = string.Empty;

        [JsonPropertyName("hostPort")]
        public int HostPort { get; set; } = 0;

        [JsonPropertyName("secureDeviceAddress")]
        public string? SecureDeviceAddress { get; set; }

        [JsonPropertyName("netherNetId")]
        public long NetherNetId { get; set; } = 0;
    }
}

