using System;
using System.Drawing;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using System.Windows.Forms;
using ZOPZ_SNIFF.Forms;

namespace ZOPZ_SNIFF.Menus
{
    public partial class Geo : Form
    {
        private GeoControl geoIpControl;
        private GeoControl geoUserControl;
        private GeoControl geoCombinedControl;

        public Geo()
        {
            InitializeComponent();

            geoIpControl = new GeoControl();
            geoUserControl = new GeoControl();
            geoCombinedControl = new GeoControl();

            panel2.Controls.Add(geoIpControl);
            panel4.Controls.Add(geoUserControl);
            panel3.Controls.Add(geoCombinedControl);
        }

        private void guna2ControlBox1_Click(object sender, EventArgs e) => Close();

        private void Geo_Load(object sender, EventArgs e)
        {
            this.Text = string.Empty;
            this.ControlBox = false;
            this.MaximizedBounds = Screen.FromHandle(this.Handle).WorkingArea;
        }

        // ===============================
        // Single-file GeoInfo model
        // ===============================
        private class GeoInfo
        {
            [JsonPropertyName("ip")] public string Ip { get; set; } = string.Empty;
            [JsonPropertyName("isp")] public string Isp { get; set; } = string.Empty;
            [JsonPropertyName("org")] public string? Organisation { get; set; }
            [JsonPropertyName("hostname")] public string? Hostname { get; set; }
            [JsonPropertyName("latitude")] public double Latitude { get; set; }
            [JsonPropertyName("longitude")] public double Longitude { get; set; }
            [JsonPropertyName("postal_code")] public string? Postcode { get; set; }
            [JsonPropertyName("city")] public string? City { get; set; }
            [JsonPropertyName("country_code")] public string? CountryCode { get; set; }
            [JsonPropertyName("country_name")] public string? Country { get; set; }
            [JsonPropertyName("continent_code")] public string? ContinentCode { get; set; }
            [JsonPropertyName("continent_name")] public string? Continent { get; set; }
            [JsonPropertyName("region")] public string? Region { get; set; }
            [JsonPropertyName("district")] public string? District { get; set; }
            [JsonPropertyName("timezone_name")] public string? Timezone { get; set; }
            [JsonPropertyName("connection_type")] public string? ConnectionType { get; set; }
            [JsonPropertyName("asn_number")] public int AsnNumber { get; set; }
            [JsonPropertyName("asn_org")] public string? AsnOrg { get; set; }
            [JsonPropertyName("asn")] public string? Asn { get; set; }
            [JsonPropertyName("currency_code")] public string? CurrencyCode { get; set; }
            [JsonPropertyName("currency_name")] public string? CurrencyName { get; set; }
            [JsonPropertyName("success")] public bool Success { get; set; }
            [JsonPropertyName("premium")] public bool Premium { get; set; }
            public string? Error { get; set; }
        }

        // ===============================
        // API call (single file)
        // ===============================
        private static async Task<GeoInfo?> GetAddressInfo(string ip)
        {
            if (string.IsNullOrWhiteSpace(ip))
                return new GeoInfo { Error = "Invalid IP address." };

            try
            {
                using HttpClient client = new HttpClient { Timeout = TimeSpan.FromSeconds(10) };
                string url = $"https://zopzsniff.xyz/geoip/{ip}";
                var response = await client.GetAsync(url);

                if (!response.IsSuccessStatusCode)
                    return new GeoInfo { Error = $"API returned: {response.StatusCode}" };

                var json = await response.Content.ReadAsStringAsync();
                if (string.IsNullOrWhiteSpace(json))
                    return new GeoInfo { Error = "Empty response from API." };

                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                var result = JsonSerializer.Deserialize<GeoInfo>(json, options);

                if (result == null) return new GeoInfo { Error = "Failed to parse API response." };

                return result;
            }
            catch (Exception ex)
            {
                return new GeoInfo { Error = ex.Message };
            }
        }

        // ===============================
        // IP Lookup
        // ===============================
        private async void guna2TextBox1_KeyDown_1(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter) return;
            e.SuppressKeyPress = true;

            string ip = guna2TextBox1.Text.Trim();
            geoIpControl.ClearData();

            var result = await GetAddressInfo(ip);
            if (result == null || !string.IsNullOrEmpty(result.Error))
            {
                MessageBox.Show(result?.Error ?? "Failed to retrieve IP info.");
                return;
            }

            AddGeoInfoToControl(result, geoIpControl);
        }

        // ===============================
        // Username Lookup
        // ===============================
        private void guna2TextBox2_KeyDown_1(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter) return;
            e.SuppressKeyPress = true;

            var results = Program.api.Labels?.Where(x => x.Name == guna2TextBox2.Text.Trim());
            geoUserControl.ClearData();

            if (results != null && results.Any())
            {
                foreach (var r in results)
                    geoUserControl.AddData("IP Address", r.Value);
            }
            else
            {
                MessageBox.Show("No users found.");
            }
        }

        // ===============================
        // Combined Lookup
        // ===============================
        private async void guna2TextBox3_KeyDown_1(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter) return;
            e.SuppressKeyPress = true;

            string ip = guna2TextBox3.Text.Trim();
            geoCombinedControl.ClearData();

            var result = await GetAddressInfo(ip);
            var userResults = Program.api.Labels?.Where(x => x.Value == ip).OrderBy(x => x.Value);

            if ((result == null || !string.IsNullOrEmpty(result.Error)) && (userResults == null || !userResults.Any()))
            {
                MessageBox.Show("No data found.");
                return;
            }

            if (userResults != null)
            {
                foreach (var user in userResults)
                {
                    if (!string.Equals(user.Name, ip, StringComparison.OrdinalIgnoreCase))
                        geoCombinedControl.AddData("Username", user.Name);
                }
            }

            if (result != null && string.IsNullOrEmpty(result.Error))
                AddGeoInfoToControl(result, geoCombinedControl);
        }

        // ===============================
        // Helper: Add GeoInfo to GeoControl
        // ===============================
        private void AddGeoInfoToControl(GeoInfo result, GeoControl control)
        {
            control.AddData("IP Address", result.Ip);
            control.AddData("ISP", result.Isp);
            control.AddData("Organization", result.Organisation);
            control.AddData("Hostname", result.Hostname);
            control.AddData("Latitude", result.Latitude.ToString());
            control.AddData("Longitude", result.Longitude.ToString());
            control.AddData("Postal Code", result.Postcode);
            control.AddData("City", result.City);
            control.AddData("Country Code", result.CountryCode);
            control.AddData("Country", result.Country);
            control.AddData("Continent Code", result.ContinentCode);
            control.AddData("Continent", result.Continent);
            control.AddData("Region", result.Region);
            control.AddData("District", result.District);
            control.AddData("Timezone", result.Timezone);
            control.AddData("Connection Type", result.ConnectionType);
            control.AddData("ASN Number", result.AsnNumber.ToString());
            control.AddData("ASN Organization", result.AsnOrg);
            control.AddData("AS", result.Asn);
            control.AddData("Currency Code", result.CurrencyCode);
            control.AddData("Currency Name", result.CurrencyName);
            control.AddData("Success", result.Success.ToString());
        }
    }
}
