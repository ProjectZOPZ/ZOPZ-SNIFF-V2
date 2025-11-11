using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using ZOPZSNIFF_WPF.Helpers;
using ZOPZSNIFF_WPF.Services;
using ZOPZSNIFF_WPF.Views;
using ZOPZ_SNIFF.Config;
using ZOPZ_SNIFF.Config.Configs;
using ZOPZ_SNIFF.Json.Info;

namespace ZOPZSNIFF_WPF.ViewModels
{
    public class GeoViewModel : BaseViewModel
    {
        private readonly InfoStorage infoStorage = Configuration.InfoStorage!;
        private string _ipAddress = string.Empty;
        private string _username = string.Empty;
        private string _combinedInput = string.Empty;

        public ObservableCollection<GeoDataItem> IpLookupData { get; } = new();
        public ObservableCollection<GeoDataItem> UsernameLookupData { get; } = new();
        public ObservableCollection<GeoDataItem> CombinedLookupData { get; } = new();

        public string IpAddress
        {
            get => _ipAddress;
            set { _ipAddress = value; OnPropertyChanged(); }
        }

        public string Username
        {
            get => _username;
            set { _username = value; OnPropertyChanged(); }
        }

        public string CombinedInput
        {
            get => _combinedInput;
            set { _combinedInput = value; OnPropertyChanged(); }
        }

        public ICommand IpLookupCommand { get; }
        public ICommand UsernameLookupCommand { get; }
        public ICommand CombinedLookupCommand { get; }

        public GeoViewModel()
        {
            IpLookupCommand = new RelayCommand(async _ => await PerformIpLookup());
            UsernameLookupCommand = new RelayCommand(_ => PerformUsernameLookup());
            CombinedLookupCommand = new RelayCommand(async _ => await PerformCombinedLookup());
        }

        private async Task PerformIpLookup()
        {
            if (string.IsNullOrWhiteSpace(IpAddress)) return;

            IpLookupData.Clear();
            var result = await GetAddressInfo(IpAddress);
            
            if (result == null || !string.IsNullOrEmpty(result.Error))
            {
                NotificationHelper.ShowNotification(result?.Error ?? "Failed to retrieve IP info.", NotificationType.Error);
                return;
            }

            AddGeoInfoToCollection(result, IpLookupData);
        }

        private void PerformUsernameLookup()
        {
            if (string.IsNullOrWhiteSpace(Username)) return;

            UsernameLookupData.Clear();
            var results = ZopzApiService.Api.Labels?.Where(x => x.Name == Username.Trim());

            if (results != null && results.Any())
            {
                foreach (var r in results)
                {
                    UsernameLookupData.Add(new GeoDataItem { Label = "IP Address", Value = r.Value });
                }
            }
            else
            {
                NotificationHelper.ShowNotification("No users found.", NotificationType.Info);
            }
        }

        private async Task PerformCombinedLookup()
        {
            if (string.IsNullOrWhiteSpace(CombinedInput)) return;

            CombinedLookupData.Clear();
            var result = await GetAddressInfo(CombinedInput);
            var userResults = ZopzApiService.Api.Labels?.Where(x => x.Value == CombinedInput).OrderBy(x => x.Value);

            if ((result == null || !string.IsNullOrEmpty(result.Error)) && (userResults == null || !userResults.Any()))
            {
                NotificationHelper.ShowNotification("No data found.", NotificationType.Info);
                return;
            }

            if (userResults != null)
            {
                foreach (var user in userResults)
                {
                    if (!string.Equals(user.Name, CombinedInput, StringComparison.OrdinalIgnoreCase))
                    {
                        CombinedLookupData.Add(new GeoDataItem { Label = "Username", Value = user.Name });
                    }
                }
            }

            if (result != null && string.IsNullOrEmpty(result.Error))
            {
                AddGeoInfoToCollection(result, CombinedLookupData);
            }
        }

        private void AddGeoInfoToCollection(GeoInfo result, ObservableCollection<GeoDataItem> collection)
        {
            collection.Add(new GeoDataItem { Label = "IP Address", Value = result.Ip });
            collection.Add(new GeoDataItem { Label = "ISP", Value = result.Isp });
            collection.Add(new GeoDataItem { Label = "Organization", Value = result.Organisation });
            collection.Add(new GeoDataItem { Label = "Hostname", Value = result.Hostname });
            collection.Add(new GeoDataItem { Label = "Latitude", Value = result.Latitude.ToString() });
            collection.Add(new GeoDataItem { Label = "Longitude", Value = result.Longitude.ToString() });
            collection.Add(new GeoDataItem { Label = "Postal Code", Value = result.Postcode });
            collection.Add(new GeoDataItem { Label = "City", Value = result.City });
            collection.Add(new GeoDataItem { Label = "Country Code", Value = result.CountryCode });
            collection.Add(new GeoDataItem { Label = "Country", Value = result.Country });
            collection.Add(new GeoDataItem { Label = "Continent Code", Value = result.ContinentCode });
            collection.Add(new GeoDataItem { Label = "Continent", Value = result.Continent });
            collection.Add(new GeoDataItem { Label = "Region", Value = result.Region });
            collection.Add(new GeoDataItem { Label = "District", Value = result.District });
            collection.Add(new GeoDataItem { Label = "Timezone", Value = result.Timezone });
            collection.Add(new GeoDataItem { Label = "Connection Type", Value = result.ConnectionType });
            collection.Add(new GeoDataItem { Label = "ASN Number", Value = result.AsnNumber.ToString() });
            collection.Add(new GeoDataItem { Label = "ASN Organization", Value = result.AsnOrg });
            collection.Add(new GeoDataItem { Label = "AS", Value = result.Asn });
            collection.Add(new GeoDataItem { Label = "Currency Code", Value = result.CurrencyCode });
            collection.Add(new GeoDataItem { Label = "Currency Name", Value = result.CurrencyName });
            collection.Add(new GeoDataItem { Label = "Success", Value = result.Success.ToString() });
        }

        private async Task<GeoInfo?> GetAddressInfo(string ip)
        {
            if (string.IsNullOrWhiteSpace(ip))
                return new GeoInfo { Error = "Invalid IP address." };

            // Check cache first
            if (infoStorage.IpInfos.TryGetValue(ip, out IpInfo? cachedInfo))
            {
                return ConvertIpInfoToGeoInfo(cachedInfo);
            }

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

                // Cache the result
                if (!string.IsNullOrEmpty(result.Ip))
                {
                    var ipInfo = ConvertGeoInfoToIpInfo(result);
                    infoStorage.IpInfos[ip] = ipInfo;
                    Configuration.SaveConfiguration(infoStorage);
                }

                return result;
            }
            catch (Exception ex)
            {
                return new GeoInfo { Error = ex.Message };
            }
        }

        private static GeoInfo ConvertIpInfoToGeoInfo(IpInfo ipInfo)
        {
            return new GeoInfo
            {
                Ip = ipInfo.Ip,
                Isp = ipInfo.Isp,
                Organisation = ipInfo.Organisation,
                Hostname = ipInfo.Hostname,
                Latitude = ipInfo.Latitude,
                Longitude = ipInfo.Longitude,
                Postcode = ipInfo.Postcode,
                City = ipInfo.City,
                CountryCode = ipInfo.CountryCode,
                Country = ipInfo.Country,
                ContinentCode = ipInfo.ContinentCode,
                Continent = ipInfo.Continent,
                Region = ipInfo.Region,
                District = ipInfo.District,
                Timezone = ipInfo.Timezone,
                ConnectionType = ipInfo.ConnectionType,
                AsnNumber = ipInfo.AsnNumber,
                AsnOrg = ipInfo.AsnOrg,
                Asn = ipInfo.Asn,
                CurrencyCode = ipInfo.CurrencyCode,
                CurrencyName = ipInfo.CurrencyName,
                Success = ipInfo.Success,
                Premium = ipInfo.Premium,
                Error = ipInfo.Error
            };
        }

        private static IpInfo ConvertGeoInfoToIpInfo(GeoInfo geoInfo)
        {
            return new IpInfo
            {
                Ip = geoInfo.Ip,
                Isp = geoInfo.Isp,
                Organisation = geoInfo.Organisation ?? string.Empty,
                Hostname = geoInfo.Hostname ?? string.Empty,
                Latitude = geoInfo.Latitude,
                Longitude = geoInfo.Longitude,
                Postcode = geoInfo.Postcode ?? string.Empty,
                City = geoInfo.City ?? string.Empty,
                CountryCode = geoInfo.CountryCode,
                Country = geoInfo.Country ?? string.Empty,
                ContinentCode = geoInfo.ContinentCode ?? string.Empty,
                Continent = geoInfo.Continent ?? string.Empty,
                Region = geoInfo.Region ?? string.Empty,
                District = geoInfo.District ?? string.Empty,
                Timezone = geoInfo.Timezone ?? string.Empty,
                ConnectionType = geoInfo.ConnectionType ?? string.Empty,
                AsnNumber = geoInfo.AsnNumber,
                AsnOrg = geoInfo.AsnOrg ?? string.Empty,
                Asn = geoInfo.Asn ?? string.Empty,
                CurrencyCode = geoInfo.CurrencyCode ?? string.Empty,
                CurrencyName = geoInfo.CurrencyName ?? string.Empty,
                Success = geoInfo.Success,
                Premium = geoInfo.Premium,
                Error = geoInfo.Error
            };
        }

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
    }

    public class GeoDataItem
    {
        public string Label { get; set; } = string.Empty;
        public string Value { get; set; } = string.Empty;
    }
}

