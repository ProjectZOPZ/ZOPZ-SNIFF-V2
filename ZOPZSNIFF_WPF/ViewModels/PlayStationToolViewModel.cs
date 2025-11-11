using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using ZOPZSNIFF_WPF.Helpers;
using ZOPZSNIFF_WPF.Views;
using ZOPZSNIFF_WPF.Views.Dialogs;

namespace ZOPZSNIFF_WPF.ViewModels
{
    public class PlayStationToolViewModel : BaseViewModel
    {
        private static readonly HttpClient client = new HttpClient();
        private string _token = string.Empty;
        private string _searchText = string.Empty;
        private string _selectedSearchType = "Search by Username";

        public ObservableCollection<PlayStationSearchResult> SearchResults { get; } = new();
        public ObservableCollection<string> SearchTypes { get; } = new()
        {
            "Search by Username",
            "Profile by Username",
            "Profile by AccountId",
            "Titles",
            "Trophies",
            "Games Played",
            "Recent Games"
        };

        public string Token
        {
            get => _token;
            set { _token = value; OnPropertyChanged(); }
        }

        public string SearchText
        {
            get => _searchText;
            set { _searchText = value; OnPropertyChanged(); }
        }

        public string SelectedSearchType
        {
            get => _selectedSearchType;
            set { _selectedSearchType = value; OnPropertyChanged(); }
        }

        public ICommand SearchCommand { get; }
        public ICommand CopyRowCommand { get; }

        public PlayStationToolViewModel(string token)
        {
            Token = token;
            SearchCommand = new RelayCommand(async _ => await PerformSearchAsync());
            CopyRowCommand = new RelayCommand(_ => CopySelectedRow());
        }

        private async Task PerformSearchAsync()
        {
            string input = SearchText.Trim();
            if (string.IsNullOrEmpty(input))
            {
                NotificationHelper.ShowNotification("Enter a username or account ID.", NotificationType.Warning);
                return;
            }

            string selected = SelectedSearchType;
            string url = "";

            if ((selected == "Profile by AccountId" || selected == "Titles" || selected == "Trophies" || selected == "Games Played") && !IsNumeric(input))
            {
                NotificationHelper.ShowNotification("This search requires a numeric Account ID.", NotificationType.Warning);
                return;
            }

            if ((selected == "Search by Username" || selected == "Profile by Username") && IsNumeric(input))
            {
                NotificationHelper.ShowNotification("This search requires a username (non-numeric).", NotificationType.Warning);
                return;
            }

            switch (selected)
            {
                case "Profile by AccountId":
                    url = $"https://zopzsniff.xyz/profile/account/{input}?NPSSO={Token}";
                    break;
                case "Titles":
                    url = $"https://zopzsniff.xyz/titles/{input}?NPSSO={Token}";
                    break;
                case "Trophies":
                    url = $"https://zopzsniff.xyz/trophies/summary/profile/{input}?NPSSO={Token}";
                    break;
                case "Games Played":
                    url = $"https://zopzsniff.xyz/games/played/{input}?NPSSO={Token}";
                    break;
                case "Search by Username":
                    url = $"https://zopzsniff.xyz/search/{input}?NPSSO={Token}";
                    break;
                case "Profile by Username":
                    url = $"https://zopzsniff.xyz/profile/username/{input}?NPSSO={Token}";
                    break;
                case "Recent Games":
                    url = $"https://zopzsniff.xyz/games/recent?NPSSO={Token}";
                    break;
                default:
                    NotificationHelper.ShowNotification("Invalid search type selected.", NotificationType.Warning);
                    return;
            }

            try
            {
                if (selected == "Search by Username")
                {
                    await LoadDataFromApiAsync(url);
                    SearchText = string.Empty;
                }
                else
                {
                    SearchResults.Clear();
                    var json = await client.GetStringAsync(url);
                    using var doc = JsonDocument.Parse(json);
                    var formatted = ParseElement(doc.RootElement);
                    MessageAlertWindow.Show("Searched Information", formatted);
                }
            }
            catch (Exception ex)
            {
                NotificationHelper.ShowNotification($"Error: {ex.Message}", NotificationType.Error);
            }
        }

        private bool IsNumeric(string input)
        {
            return ulong.TryParse(input, out _);
        }

        private async Task LoadDataFromApiAsync(string url)
        {
            SearchResults.Clear();

            try
            {
                string json = await client.GetStringAsync(url);
                var root = JsonDocument.Parse(json).RootElement;

                var domainResponses = root.GetProperty("domainResponses");
                foreach (var domainResponse in domainResponses.EnumerateArray())
                {
                    if (domainResponse.TryGetProperty("results", out JsonElement results))
                    {
                        foreach (var result in results.EnumerateArray())
                        {
                            var sm = result.GetProperty("socialMetadata");

                            string accountId = sm.GetProperty("accountId").GetString() ?? string.Empty;
                            string onlineId = sm.GetProperty("onlineId").GetString() ?? string.Empty;
                            string country = sm.GetProperty("country").GetString() ?? string.Empty;
                            string language = sm.GetProperty("language").GetString() ?? string.Empty;
                            bool isPsPlus = sm.GetProperty("isPsPlus").GetBoolean();
                            string avatarUrl = sm.GetProperty("avatarUrl").GetString() ?? string.Empty;

                            BitmapImage? avatar = null;
                            if (!string.IsNullOrEmpty(avatarUrl))
                            {
                                try
                                {
                                    var bytes = await client.GetByteArrayAsync(avatarUrl);
                                    avatar = new BitmapImage();
                                    avatar.BeginInit();
                                    avatar.StreamSource = new System.IO.MemoryStream(bytes);
                                    avatar.CacheOption = BitmapCacheOption.OnLoad;
                                    avatar.EndInit();
                                    avatar.Freeze();
                                }
                                catch { }
                            }

                            SearchResults.Add(new PlayStationSearchResult
                            {
                                Avatar = avatar,
                                OnlineId = onlineId,
                                AccountId = accountId,
                                Country = country,
                                Language = language,
                                IsPsPlus = isPsPlus
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                NotificationHelper.ShowNotification($"Error loading data: {ex.Message}", NotificationType.Error);
            }
        }

        private string ParseElement(JsonElement element)
        {
            string result = "";

            if (element.ValueKind == JsonValueKind.Object)
            {
                foreach (var property in element.EnumerateObject())
                {
                    var value = property.Value;
                    if (value.ValueKind == JsonValueKind.Object || value.ValueKind == JsonValueKind.Array)
                    {
                        result += $"{Capitalize(property.Name)}:\n";
                        result += ParseElement(value);
                    }
                    else
                    {
                        result += $"{Capitalize(property.Name)}: {FormatValue(value)}\n";
                    }
                }
            }
            else if (element.ValueKind == JsonValueKind.Array)
            {
                foreach (var item in element.EnumerateArray())
                {
                    result += ParseElement(item);
                    result += "======================================\n";
                }
            }

            return result;
        }

        private string Capitalize(string input)
        {
            if (string.IsNullOrEmpty(input)) return input;
            return char.ToUpper(input[0]) + input.Substring(1);
        }

        private string FormatValue(JsonElement element)
        {
            return element.ValueKind switch
            {
                JsonValueKind.String => element.GetString() ?? "",
                JsonValueKind.Number => element.GetRawText(),
                JsonValueKind.True => "true",
                JsonValueKind.False => "false",
                JsonValueKind.Null => "null",
                _ => ""
            };
        }

        private void CopySelectedRow()
        {
            // Implementation for copying selected row
        }
    }

    public class PlayStationSearchResult
    {
        public BitmapImage? Avatar { get; set; }
        public string OnlineId { get; set; } = string.Empty;
        public string AccountId { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
        public string Language { get; set; } = string.Empty;
        public bool IsPsPlus { get; set; }
    }
}

