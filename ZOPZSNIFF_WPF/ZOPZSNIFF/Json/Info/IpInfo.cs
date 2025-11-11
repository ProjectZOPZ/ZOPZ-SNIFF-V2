using System.Text.Json.Serialization;

namespace ZOPZ_SNIFF.Json.Info
{
    public class IpInfo
    {
        [JsonPropertyName("ip")]
        public string Ip { get; set; } = string.Empty;

        [JsonPropertyName("isp")]
        public string Isp { get; set; } = string.Empty;

        [JsonPropertyName("org")]
        public string Organisation { get; set; } = string.Empty;

        [JsonPropertyName("hostname")]
        public string Hostname { get; set; } = string.Empty;

        [JsonPropertyName("latitude")]
        public double Latitude { get; set; } = double.MaxValue;

        [JsonPropertyName("longitude")]
        public double Longitude { get; set; } = double.MaxValue;

        [JsonPropertyName("postal_code")]
        public string Postcode { get; set; } = string.Empty;

        [JsonPropertyName("city")]
        public string City { get; set; } = string.Empty;

        [JsonPropertyName("country_code")]
        public string ?CountryCode { get; set; }

        [JsonPropertyName("country_name")]
        public string Country { get; set; } = string.Empty;

        [JsonPropertyName("continent_code")]
        public string ContinentCode { get; set; } = string.Empty;

        [JsonPropertyName("continent_name")]
        public string Continent { get; set; } = string.Empty;

        [JsonPropertyName("region")]
        public string Region { get; set; } = string.Empty;

        [JsonPropertyName("district")]
        public string District { get; set; } = string.Empty;

        [JsonPropertyName("timezone_name")]
        public string Timezone { get; set; } = string.Empty;

        [JsonPropertyName("connection_type")]
        public string ConnectionType { get; set; } = string.Empty;

        [JsonPropertyName("asn_number")]
        public int AsnNumber { get; set; } = 0;

        [JsonPropertyName("asn_org")]
        public string AsnOrg { get; set; } = string.Empty;

        [JsonPropertyName("asn")]
        public string Asn { get; set; } = string.Empty;

        [JsonPropertyName("currency_code")]
        public string CurrencyCode { get; set; } = string.Empty;

        [JsonPropertyName("currency_name")]
        public string CurrencyName { get; set; } = string.Empty;

        [JsonPropertyName("success")]
        public bool Success { get; set; } = false;

        [JsonPropertyName("premium")]
        public bool Premium { get; set; } = false;

        [JsonPropertyName("error")]
        public string? Error { get; set; } = string.Empty;
    }
}
