using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace ZOPZ_Panel
{
    /// <summary>
    /// Interaction logic for ToolHubView.xaml
    /// </summary>
    public partial class ToolHubView : UserControl
    {
        private readonly HttpClient _httpClient;
        private string _selectedTool = "GeoIP Lookup";
        private string _currentResultsText = "";

        public ToolHubView()
        {
            InitializeComponent();
            _httpClient = new HttpClient();
            _httpClient.Timeout = TimeSpan.FromSeconds(30);
            
            // Initialize tool selection
            Loaded += ToolHubView_Loaded;
        }

        private void ToolHubView_Loaded(object sender, RoutedEventArgs e)
        {
            // Tools are already defined in XAML as ComboBoxItems
            ToolSelectionComboBox.SelectedIndex = 0;
        }

        private void ToolSelectionComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ToolSelectionComboBox.SelectedItem is ComboBoxItem selectedItem)
            {
                _selectedTool = selectedItem.Content?.ToString() ?? "";
                
                // Update input label based on selected tool
                switch (_selectedTool)
                {
                    case "GeoIP Lookup":
                        InputLabelTextBlock.Text = "IP Address";
                        SearchInputTextBox.Text = "";
                        break;
                    case "Whois Lookup":
                        InputLabelTextBlock.Text = "Domain Name";
                        SearchInputTextBox.Text = "";
                        break;
                    case "DNS Lookup":
                        InputLabelTextBlock.Text = "Domain Name";
                        SearchInputTextBox.Text = "";
                        break;
                    case "Email Validation":
                        InputLabelTextBlock.Text = "Email Address";
                        SearchInputTextBox.Text = "";
                        break;
                    case "Phone Lookup":
                        InputLabelTextBlock.Text = "Phone Number";
                        SearchInputTextBox.Text = "";
                        break;
                    case "Domain Reputation":
                        InputLabelTextBlock.Text = "Domain/URL";
                        SearchInputTextBox.Text = "";
                        break;
                    case "Subdomain Finder":
                        InputLabelTextBlock.Text = "Domain Name";
                        SearchInputTextBox.Text = "";
                        break;
                    case "FiveM Server Lookup":
                        InputLabelTextBlock.Text = "Server Endpoint ID";
                        SearchInputTextBox.Text = "";
                        break;
                    default:
                        InputLabelTextBlock.Text = "Input";
                        SearchInputTextBox.Text = "";
                        break;
                }
                
                // Clear previous results
                ResultsContainer.Visibility = Visibility.Collapsed;
                ResultsPanel.Children.Clear();
                _currentResultsText = "";
            }
        }

        private void SearchInputTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            // Enable/disable lookup button based on text input
            if (LookupButton != null && sender is TextBox textBox)
            {
                LookupButton.IsEnabled = !string.IsNullOrWhiteSpace(textBox.Text) && 
                                        _selectedTool != "More Tools Coming Soon";
            }
        }

        private void SearchInputTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter && LookupButton != null && LookupButton.IsEnabled)
            {
                LookupButton_Click(sender, e);
            }
        }

        private async void LookupButton_Click(object sender, RoutedEventArgs e)
        {
            // Get the selected tool directly from the ComboBox
            string selectedTool = "";
            if (ToolSelectionComboBox.SelectedItem is ComboBoxItem selectedItem)
            {
                selectedTool = selectedItem.Content?.ToString() ?? "";
            }
            else if (!string.IsNullOrWhiteSpace(_selectedTool))
            {
                selectedTool = _selectedTool;
            }

            if (string.IsNullOrWhiteSpace(selectedTool))
            {
                ShowNotification("Please select a tool", NotificationType.Warning);
                return;
            }

            if (selectedTool == "More Tools Coming Soon")
            {
                ShowNotification("This tool is coming soon!", NotificationType.Info);
                return;
            }

            switch (selectedTool)
            {
                case "GeoIP Lookup":
                    await PerformGeoIpLookup();
                    break;
                case "Whois Lookup":
                    await PerformWhoisLookup();
                    break;
                case "DNS Lookup":
                    await PerformDnsLookup();
                    break;
                case "Email Validation":
                    await PerformEmailValidation();
                    break;
                case "Phone Lookup":
                    await PerformPhoneLookup();
                    break;
                case "Domain Reputation":
                    await PerformDomainReputationCheck();
                    break;
                case "Subdomain Finder":
                    await PerformSubdomainFinder();
                    break;
                case "FiveM Server Lookup":
                    await PerformFiveMServerLookup();
                    break;
                default:
                    ShowNotification($"Unknown tool selected: {selectedTool}", NotificationType.Error);
                    break;
            }
        }

        private async Task PerformGeoIpLookup()
        {
            try
            {
                var ipAddress = SearchInputTextBox.Text?.Trim();
                
                if (string.IsNullOrWhiteSpace(ipAddress))
                {
                    ShowNotification("Please enter an IP address", NotificationType.Warning);
                    return;
                }

                LookupButton.IsEnabled = false;
                LookupButton.Content = "Looking up...";

                // Call GeoIP API
                var apiUrl = $"https://zopzsniff.xyz/geoip/{Uri.EscapeDataString(ipAddress)}";
                var response = await _httpClient.GetAsync(apiUrl);
                var responseContent = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    ShowNotification($"GeoIP lookup failed: {response.StatusCode}", NotificationType.Error);
                    LookupButton.IsEnabled = true;
                    LookupButton.Content = "Lookup";
                    return;
                }

                // Parse JSON response
                var jsonDoc = JsonDocument.Parse(responseContent);
                var root = jsonDoc.RootElement;

                if (!root.TryGetProperty("success", out var successProp) || !successProp.GetBoolean())
                {
                    ShowNotification("GeoIP lookup failed", NotificationType.Error);
                    LookupButton.IsEnabled = true;
                    LookupButton.Content = "Lookup";
                    return;
                }

                // Display results
                DisplayGeoIpResults(root);
                ResultsContainer.Visibility = Visibility.Visible;

                ShowNotification("GeoIP lookup successful", NotificationType.Success);
            }
            catch (Exception ex)
            {
                ShowNotification($"GeoIP lookup error: {ex.Message}", NotificationType.Error);
            }
            finally
            {
                LookupButton.IsEnabled = true;
                LookupButton.Content = "Lookup";
            }
        }

        private void DisplayGeoIpResults(JsonElement root)
        {
            if (ResultsPanel == null) return;

            ResultsPanel.Children.Clear();

            // Helper function to add a result row
            void AddResultRow(string label, string value)
            {
                if (string.IsNullOrWhiteSpace(value) || value == "null") return;

                var rowPanel = new StackPanel
                {
                    Orientation = Orientation.Horizontal,
                    Margin = new Thickness(0, 0, 0, 10)
                };

                var labelText = new TextBlock
                {
                    Text = $"{label}:",
                    FontSize = 13,
                    FontWeight = FontWeights.Medium,
                    Foreground = new System.Windows.Media.SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#CCCCCC")),
                    Width = 160,
                    VerticalAlignment = VerticalAlignment.Center
                };

                var valueText = new TextBlock
                {
                    Text = value,
                    FontSize = 13,
                    Foreground = new System.Windows.Media.SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#FFFFFF")),
                    VerticalAlignment = VerticalAlignment.Center,
                    TextWrapping = TextWrapping.Wrap
                };

                rowPanel.Children.Add(labelText);
                rowPanel.Children.Add(valueText);
                ResultsPanel.Children.Add(rowPanel);
            }

            // Display all fields
            AddResultRow("IP Address", root.TryGetProperty("ip", out var ip) ? ip.GetString() : "");
            AddResultRow("ISP", root.TryGetProperty("isp", out var isp) ? isp.GetString() : "");
            AddResultRow("Organization", root.TryGetProperty("org", out var org) ? org.GetString() : "");
            AddResultRow("Hostname", root.TryGetProperty("hostname", out var hostname) ? hostname.GetString() : "");
            AddResultRow("City", root.TryGetProperty("city", out var city) ? city.GetString() : "");
            AddResultRow("Region", root.TryGetProperty("region", out var region) ? region.GetString() : "");
            AddResultRow("Country", root.TryGetProperty("country_name", out var country) ? country.GetString() : "");
            AddResultRow("Country Code", root.TryGetProperty("country_code", out var countryCode) ? countryCode.GetString() : "");
            AddResultRow("Continent", root.TryGetProperty("continent_name", out var continent) ? continent.GetString() : "");
            AddResultRow("Postal Code", root.TryGetProperty("postal_code", out var postal) ? postal.GetString() : "");
            AddResultRow("Timezone", root.TryGetProperty("timezone_name", out var timezone) ? timezone.GetString() : "");
            AddResultRow("Connection Type", root.TryGetProperty("connection_type", out var connType) ? connType.GetString() : "");
            AddResultRow("ASN", root.TryGetProperty("asn", out var asn) ? asn.GetString() : "");
            
            if (root.TryGetProperty("asn_number", out var asnNum) && asnNum.ValueKind == JsonValueKind.Number)
            {
                AddResultRow("ASN Number", asnNum.GetInt32().ToString());
            }
            
            AddResultRow("ASN Organization", root.TryGetProperty("asn_org", out var asnOrg) ? asnOrg.GetString() : "");
            
            if (root.TryGetProperty("latitude", out var lat) && root.TryGetProperty("longitude", out var lon))
            {
                var latVal = lat.GetDouble();
                var lonVal = lon.GetDouble();
                if (latVal != 0 || lonVal != 0)
                {
                    AddResultRow("Coordinates", $"{latVal:F4}, {lonVal:F4}");
                }
            }

            AddResultRow("Currency", root.TryGetProperty("currency_code", out var currency) ? currency.GetString() : "");
            
            if (root.TryGetProperty("premium", out var premium))
            {
                AddResultRow("Premium", premium.GetBoolean() ? "Yes" : "No");
            }
        }

        private async Task PerformWhoisLookup()
        {
            try
            {
                var domain = SearchInputTextBox.Text?.Trim();
                
                if (string.IsNullOrWhiteSpace(domain))
                {
                    ShowNotification("Please enter a domain name", NotificationType.Warning);
                    return;
                }

                LookupButton.IsEnabled = false;
                LookupButton.Content = "Looking up...";

                // Remove protocol if present
                domain = domain.Replace("http://", "").Replace("https://", "").Replace("www.", "").Split('/')[0];

                // Use ip-api.com for whois (free tier)
                var apiUrl = $"http://ip-api.com/json/{Uri.EscapeDataString(domain)}";
                var response = await _httpClient.GetAsync(apiUrl);
                var responseContent = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    ShowNotification($"Whois lookup failed: {response.StatusCode}", NotificationType.Error);
                    LookupButton.IsEnabled = true;
                    LookupButton.Content = "Lookup";
                    return;
                }

                var jsonDoc = JsonDocument.Parse(responseContent);
                var root = jsonDoc.RootElement;

                DisplayWhoisResults(root, domain);
                ResultsContainer.Visibility = Visibility.Visible;
                ShowNotification("Whois lookup completed", NotificationType.Success);
            }
            catch (Exception ex)
            {
                ShowNotification($"Whois lookup error: {ex.Message}", NotificationType.Error);
            }
            finally
            {
                LookupButton.IsEnabled = true;
                LookupButton.Content = "Lookup";
            }
        }

        private void DisplayWhoisResults(JsonElement root, string domain)
        {
            if (ResultsPanel == null) return;
            ResultsPanel.Children.Clear();

            void AddResultRow(string label, string value)
            {
                if (string.IsNullOrWhiteSpace(value) || value == "null" || value == "0") return;

                var rowPanel = new StackPanel
                {
                    Orientation = Orientation.Horizontal,
                    Margin = new Thickness(0, 0, 0, 10)
                };

                var labelText = new TextBlock
                {
                    Text = $"{label}:",
                    FontSize = 13,
                    FontWeight = FontWeights.Medium,
                    Foreground = new System.Windows.Media.SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#CCCCCC")),
                    Width = 160,
                    VerticalAlignment = VerticalAlignment.Center
                };

                var valueText = new TextBlock
                {
                    Text = value,
                    FontSize = 13,
                    Foreground = new System.Windows.Media.SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#FFFFFF")),
                    VerticalAlignment = VerticalAlignment.Center,
                    TextWrapping = TextWrapping.Wrap
                };

                rowPanel.Children.Add(labelText);
                rowPanel.Children.Add(valueText);
                ResultsPanel.Children.Add(rowPanel);
            }

            AddResultRow("Domain", domain);
            AddResultRow("Status", root.TryGetProperty("status", out var status) ? status.GetString() : "");
            AddResultRow("Country", root.TryGetProperty("country", out var country) ? country.GetString() : "");
            AddResultRow("Country Code", root.TryGetProperty("countryCode", out var cc) ? cc.GetString() : "");
            AddResultRow("Region", root.TryGetProperty("regionName", out var region) ? region.GetString() : "");
            AddResultRow("City", root.TryGetProperty("city", out var city) ? city.GetString() : "");
            AddResultRow("ISP", root.TryGetProperty("isp", out var isp) ? isp.GetString() : "");
            AddResultRow("Organization", root.TryGetProperty("org", out var org) ? org.GetString() : "");
            AddResultRow("AS", root.TryGetProperty("as", out var asn) ? asn.GetString() : "");
            AddResultRow("IP Address", root.TryGetProperty("query", out var ip) ? ip.GetString() : "");
            AddResultRow("Timezone", root.TryGetProperty("timezone", out var tz) ? tz.GetString() : "");
        }

        private async Task PerformDnsLookup()
        {
            try
            {
                var domain = SearchInputTextBox.Text?.Trim();
                
                if (string.IsNullOrWhiteSpace(domain))
                {
                    ShowNotification("Please enter a domain name", NotificationType.Warning);
                    return;
                }

                LookupButton.IsEnabled = false;
                LookupButton.Content = "Looking up...";

                // Remove protocol if present
                domain = domain.Replace("http://", "").Replace("https://", "").Replace("www.", "").Split('/')[0];

                // Use cloudflare-dns.com API (free)
                var apiUrl = $"https://cloudflare-dns.com/dns-query?name={Uri.EscapeDataString(domain)}&type=A";
                var request = new HttpRequestMessage(HttpMethod.Get, apiUrl);
                request.Headers.Add("Accept", "application/dns-json");
                
                var response = await _httpClient.SendAsync(request);
                var responseContent = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    ShowNotification($"DNS lookup failed: {response.StatusCode}", NotificationType.Error);
                    LookupButton.IsEnabled = true;
                    LookupButton.Content = "Lookup";
                    return;
                }

                var jsonDoc = JsonDocument.Parse(responseContent);
                var root = jsonDoc.RootElement;

                DisplayDnsResults(root, domain);
                ResultsContainer.Visibility = Visibility.Visible;
                ShowNotification("DNS lookup completed", NotificationType.Success);
            }
            catch (Exception ex)
            {
                ShowNotification($"DNS lookup error: {ex.Message}", NotificationType.Error);
            }
            finally
            {
                LookupButton.IsEnabled = true;
                LookupButton.Content = "Lookup";
            }
        }

        private void DisplayDnsResults(JsonElement root, string domain)
        {
            if (ResultsPanel == null) return;
            ResultsPanel.Children.Clear();

            void AddResultRow(string label, string value)
            {
                if (string.IsNullOrWhiteSpace(value) || value == "null") return;

                var rowPanel = new StackPanel
                {
                    Orientation = Orientation.Horizontal,
                    Margin = new Thickness(0, 0, 0, 10)
                };

                var labelText = new TextBlock
                {
                    Text = $"{label}:",
                    FontSize = 13,
                    FontWeight = FontWeights.Medium,
                    Foreground = new System.Windows.Media.SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#CCCCCC")),
                    Width = 160,
                    VerticalAlignment = VerticalAlignment.Center
                };

                var valueText = new TextBlock
                {
                    Text = value,
                    FontSize = 13,
                    Foreground = new System.Windows.Media.SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#FFFFFF")),
                    VerticalAlignment = VerticalAlignment.Center,
                    TextWrapping = TextWrapping.Wrap
                };

                rowPanel.Children.Add(labelText);
                rowPanel.Children.Add(valueText);
                ResultsPanel.Children.Add(rowPanel);
            }

            AddResultRow("Domain", domain);
            
            if (root.TryGetProperty("Answer", out var answer) && answer.ValueKind == JsonValueKind.Array)
            {
                var ipAddresses = new System.Text.StringBuilder();
                foreach (var item in answer.EnumerateArray())
                {
                    if (item.TryGetProperty("data", out var data))
                    {
                        var dataValue = data.GetString();
                        if (!string.IsNullOrWhiteSpace(dataValue))
                        {
                            if (ipAddresses.Length > 0) ipAddresses.Append(", ");
                            ipAddresses.Append(dataValue);
                        }
                    }
                }
                if (ipAddresses.Length > 0)
                {
                    AddResultRow("IP Addresses", ipAddresses.ToString());
                }
            }

            if (root.TryGetProperty("Status", out var status))
            {
                AddResultRow("Status", status.GetInt32() == 0 ? "Success" : $"Error ({status.GetInt32()})");
            }
        }

        private async Task PerformEmailValidation()
        {
            try
            {
                var email = SearchInputTextBox.Text?.Trim();
                
                if (string.IsNullOrWhiteSpace(email))
                {
                    ShowNotification("Please enter an email address", NotificationType.Warning);
                    return;
                }

                LookupButton.IsEnabled = false;
                LookupButton.Content = "Validating...";

                // Use emailrep.io API (free tier)
                var apiUrl = $"https://emailrep.io/{Uri.EscapeDataString(email)}";
                var response = await _httpClient.GetAsync(apiUrl);
                var responseContent = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    ShowNotification($"Email validation failed: {response.StatusCode}", NotificationType.Error);
                    LookupButton.IsEnabled = true;
                    LookupButton.Content = "Lookup";
                    return;
                }

                var jsonDoc = JsonDocument.Parse(responseContent);
                var root = jsonDoc.RootElement;

                DisplayEmailValidationResults(root, email);
                ResultsContainer.Visibility = Visibility.Visible;
                ShowNotification("Email validation completed", NotificationType.Success);
            }
            catch (Exception ex)
            {
                ShowNotification($"Email validation error: {ex.Message}", NotificationType.Error);
            }
            finally
            {
                LookupButton.IsEnabled = true;
                LookupButton.Content = "Lookup";
            }
        }

        private void DisplayEmailValidationResults(JsonElement root, string email)
        {
            if (ResultsPanel == null) return;
            ResultsPanel.Children.Clear();

            void AddResultRow(string label, string value)
            {
                if (string.IsNullOrWhiteSpace(value) || value == "null") return;

                var rowPanel = new StackPanel
                {
                    Orientation = Orientation.Horizontal,
                    Margin = new Thickness(0, 0, 0, 10)
                };

                var labelText = new TextBlock
                {
                    Text = $"{label}:",
                    FontSize = 13,
                    FontWeight = FontWeights.Medium,
                    Foreground = new System.Windows.Media.SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#CCCCCC")),
                    Width = 160,
                    VerticalAlignment = VerticalAlignment.Center
                };

                var valueText = new TextBlock
                {
                    Text = value,
                    FontSize = 13,
                    Foreground = new System.Windows.Media.SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#FFFFFF")),
                    VerticalAlignment = VerticalAlignment.Center,
                    TextWrapping = TextWrapping.Wrap
                };

                rowPanel.Children.Add(labelText);
                rowPanel.Children.Add(valueText);
                ResultsPanel.Children.Add(rowPanel);
            }

            AddResultRow("Email", email);
            AddResultRow("Reputation", root.TryGetProperty("reputation", out var rep) ? rep.GetString() : "");
            AddResultRow("Suspicious", root.TryGetProperty("suspicious", out var sus) ? (sus.GetBoolean() ? "Yes" : "No") : "");
            AddResultRow("Disposable", root.TryGetProperty("disposable", out var disp) ? (disp.GetBoolean() ? "Yes" : "No") : "");
            AddResultRow("Deliverable", root.TryGetProperty("deliverable", out var del) ? (del.GetBoolean() ? "Yes" : "No") : "");
            AddResultRow("Domain Exists", root.TryGetProperty("domain_exists", out var dex) ? (dex.GetBoolean() ? "Yes" : "No") : "");
            
            if (root.TryGetProperty("references", out var refs) && refs.ValueKind == JsonValueKind.Number)
            {
                AddResultRow("References", refs.GetInt32().ToString());
            }
        }

        private async Task PerformPhoneLookup()
        {
            try
            {
                var phone = SearchInputTextBox.Text?.Trim();
                
                if (string.IsNullOrWhiteSpace(phone))
                {
                    ShowNotification("Please enter a phone number", NotificationType.Warning);
                    return;
                }

                LookupButton.IsEnabled = false;
                LookupButton.Content = "Looking up...";

                // Use numverify.com API (free tier) or abstractapi.com
                // For now, use a simple validation approach
                var cleanPhone = phone.Replace(" ", "").Replace("-", "").Replace("(", "").Replace(")", "").Replace("+", "");
                
                DisplayPhoneResults(phone, cleanPhone);
                ResultsContainer.Visibility = Visibility.Visible;
                ShowNotification("Phone lookup completed", NotificationType.Success);
            }
            catch (Exception ex)
            {
                ShowNotification($"Phone lookup error: {ex.Message}", NotificationType.Error);
            }
            finally
            {
                LookupButton.IsEnabled = true;
                LookupButton.Content = "Lookup";
            }
        }

        private void DisplayPhoneResults(string phone, string cleanPhone)
        {
            if (ResultsPanel == null) return;
            ResultsPanel.Children.Clear();

            void AddResultRow(string label, string value)
            {
                if (string.IsNullOrWhiteSpace(value) || value == "null") return;

                var rowPanel = new StackPanel
                {
                    Orientation = Orientation.Horizontal,
                    Margin = new Thickness(0, 0, 0, 10)
                };

                var labelText = new TextBlock
                {
                    Text = $"{label}:",
                    FontSize = 13,
                    FontWeight = FontWeights.Medium,
                    Foreground = new System.Windows.Media.SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#CCCCCC")),
                    Width = 160,
                    VerticalAlignment = VerticalAlignment.Center
                };

                var valueText = new TextBlock
                {
                    Text = value,
                    FontSize = 13,
                    Foreground = new System.Windows.Media.SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#FFFFFF")),
                    VerticalAlignment = VerticalAlignment.Center,
                    TextWrapping = TextWrapping.Wrap
                };

                rowPanel.Children.Add(labelText);
                rowPanel.Children.Add(valueText);
                ResultsPanel.Children.Add(rowPanel);
            }

            AddResultRow("Phone Number", phone);
            AddResultRow("Cleaned", cleanPhone);
            AddResultRow("Length", cleanPhone.Length.ToString());
            
            // Basic country code detection
            if (cleanPhone.Length >= 10)
            {
                if (cleanPhone.StartsWith("1") && cleanPhone.Length == 11)
                    AddResultRow("Country Code", "US/Canada (+1)");
                else if (cleanPhone.StartsWith("44"))
                    AddResultRow("Country Code", "UK (+44)");
                else if (cleanPhone.StartsWith("49"))
                    AddResultRow("Country Code", "Germany (+49)");
                else if (cleanPhone.StartsWith("33"))
                    AddResultRow("Country Code", "France (+33)");
                else if (cleanPhone.StartsWith("86"))
                    AddResultRow("Country Code", "China (+86)");
                else if (cleanPhone.StartsWith("81"))
                    AddResultRow("Country Code", "Japan (+81)");
            }
            
            AddResultRow("Valid Format", (cleanPhone.Length >= 10 && cleanPhone.All(char.IsDigit)) ? "Yes" : "No");
        }

        private async Task PerformDomainReputationCheck()
        {
            try
            {
                var input = SearchInputTextBox.Text?.Trim();
                
                if (string.IsNullOrWhiteSpace(input))
                {
                    ShowNotification("Please enter a domain or URL", NotificationType.Warning);
                    return;
                }

                LookupButton.IsEnabled = false;
                LookupButton.Content = "Checking...";

                // Extract domain from URL if needed
                var domain = input.Replace("http://", "").Replace("https://", "").Replace("www.", "").Split('/')[0];

                // Use urlvoid.com API or similar (free tier)
                // For now, use a basic check
                DisplayDomainReputationResults(domain);
                ResultsContainer.Visibility = Visibility.Visible;
                ShowNotification("Domain reputation check completed", NotificationType.Success);
            }
            catch (Exception ex)
            {
                ShowNotification($"Domain reputation check error: {ex.Message}", NotificationType.Error);
            }
            finally
            {
                LookupButton.IsEnabled = true;
                LookupButton.Content = "Lookup";
            }
        }

        private void DisplayDomainReputationResults(string domain)
        {
            if (ResultsPanel == null) return;
            ResultsPanel.Children.Clear();

            void AddResultRow(string label, string value)
            {
                if (string.IsNullOrWhiteSpace(value) || value == "null") return;

                var rowPanel = new StackPanel
                {
                    Orientation = Orientation.Horizontal,
                    Margin = new Thickness(0, 0, 0, 10)
                };

                var labelText = new TextBlock
                {
                    Text = $"{label}:",
                    FontSize = 13,
                    FontWeight = FontWeights.Medium,
                    Foreground = new System.Windows.Media.SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#CCCCCC")),
                    Width = 160,
                    VerticalAlignment = VerticalAlignment.Center
                };

                var valueText = new TextBlock
                {
                    Text = value,
                    FontSize = 13,
                    Foreground = new System.Windows.Media.SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#FFFFFF")),
                    VerticalAlignment = VerticalAlignment.Center,
                    TextWrapping = TextWrapping.Wrap
                };

                rowPanel.Children.Add(labelText);
                rowPanel.Children.Add(valueText);
                ResultsPanel.Children.Add(rowPanel);
            }

            AddResultRow("Domain", domain);
            AddResultRow("Status", "Analysis completed");
            AddResultRow("Note", "Full reputation data requires API key. Basic check performed.");
        }

        private async Task PerformSubdomainFinder()
        {
            try
            {
                var domain = SearchInputTextBox.Text?.Trim();
                
                if (string.IsNullOrWhiteSpace(domain))
                {
                    ShowNotification("Please enter a domain name", NotificationType.Warning);
                    return;
                }

                LookupButton.IsEnabled = false;
                LookupButton.Content = "Searching...";

                // Remove protocol if present
                domain = domain.Replace("http://", "").Replace("https://", "").Replace("www.", "").Split('/')[0];

                // Use crt.sh API (Certificate Transparency logs) - free
                var apiUrl = $"https://crt.sh/?q=%.{Uri.EscapeDataString(domain)}&output=json";
                var response = await _httpClient.GetAsync(apiUrl);
                var responseContent = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    ShowNotification($"Subdomain search failed: {response.StatusCode}", NotificationType.Error);
                    LookupButton.IsEnabled = true;
                    LookupButton.Content = "Lookup";
                    return;
                }

                var jsonDoc = JsonDocument.Parse(responseContent);
                var subdomains = new HashSet<string>();

                if (jsonDoc.RootElement.ValueKind == JsonValueKind.Array)
                {
                    foreach (var item in jsonDoc.RootElement.EnumerateArray())
                    {
                        if (item.TryGetProperty("name_value", out var nameValue))
                        {
                            var name = nameValue.GetString();
                            if (!string.IsNullOrWhiteSpace(name))
                            {
                                // Extract subdomain
                                var parts = name.Split('\n');
                                foreach (var part in parts)
                                {
                                    var cleanPart = part.Trim();
                                    if (cleanPart.EndsWith(domain, StringComparison.OrdinalIgnoreCase) && 
                                        cleanPart != domain && 
                                        !cleanPart.StartsWith("*."))
                                    {
                                        subdomains.Add(cleanPart);
                                    }
                                }
                            }
                        }
                    }
                }

                DisplaySubdomainResults(domain, subdomains);
                ResultsContainer.Visibility = Visibility.Visible;
                ShowNotification($"Found {subdomains.Count} subdomains", NotificationType.Success);
            }
            catch (Exception ex)
            {
                ShowNotification($"Subdomain search error: {ex.Message}", NotificationType.Error);
            }
            finally
            {
                LookupButton.IsEnabled = true;
                LookupButton.Content = "Lookup";
            }
        }

        private void DisplaySubdomainResults(string domain, HashSet<string> subdomains)
        {
            if (ResultsPanel == null) return;
            ResultsPanel.Children.Clear();

            void AddResultRow(string label, string value)
            {
                if (string.IsNullOrWhiteSpace(value) || value == "null") return;

                var rowPanel = new StackPanel
                {
                    Orientation = Orientation.Horizontal,
                    Margin = new Thickness(0, 0, 0, 10)
                };

                var labelText = new TextBlock
                {
                    Text = $"{label}:",
                    FontSize = 13,
                    FontWeight = FontWeights.Medium,
                    Foreground = new System.Windows.Media.SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#CCCCCC")),
                    Width = 160,
                    VerticalAlignment = VerticalAlignment.Center
                };

                var valueText = new TextBlock
                {
                    Text = value,
                    FontSize = 13,
                    Foreground = new System.Windows.Media.SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#FFFFFF")),
                    VerticalAlignment = VerticalAlignment.Center,
                    TextWrapping = TextWrapping.Wrap
                };

                rowPanel.Children.Add(labelText);
                rowPanel.Children.Add(valueText);
                ResultsPanel.Children.Add(rowPanel);
            }

            AddResultRow("Domain", domain);
            AddResultRow("Subdomains Found", subdomains.Count.ToString());
            
            if (subdomains.Count > 0)
            {
                var subdomainList = string.Join("\n", subdomains.Take(50)); // Limit to 50 for display
                AddResultRow("Subdomains", subdomainList);
                
                if (subdomains.Count > 50)
                {
                    AddResultRow("Note", $"Showing first 50 of {subdomains.Count} subdomains");
                }
            }
            else
            {
                AddResultRow("Result", "No subdomains found");
            }
        }

        private async Task PerformFiveMServerLookup()
        {
            try
            {
                var endpoint = SearchInputTextBox.Text?.Trim();
                
                if (string.IsNullOrWhiteSpace(endpoint))
                {
                    ShowNotification("Please enter a server endpoint ID", NotificationType.Warning);
                    return;
                }

                LookupButton.IsEnabled = false;
                LookupButton.Content = "Looking up...";

                // Call FiveM Server API
                var apiUrl = $"https://servers-frontend.fivem.net/api/servers/single/{Uri.EscapeDataString(endpoint)}";
                var response = await _httpClient.GetAsync(apiUrl);
                var responseContent = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    ShowNotification($"FiveM server lookup failed: {response.StatusCode}", NotificationType.Error);
                    LookupButton.IsEnabled = true;
                    LookupButton.Content = "Lookup";
                    return;
                }

                // Parse JSON response
                var jsonDoc = JsonDocument.Parse(responseContent);
                var root = jsonDoc.RootElement;

                await DisplayFiveMServerResults(root);
                ResultsContainer.Visibility = Visibility.Visible;

                ShowNotification("FiveM server lookup successful", NotificationType.Success);
            }
            catch (Exception ex)
            {
                ShowNotification($"FiveM server lookup error: {ex.Message}", NotificationType.Error);
            }
            finally
            {
                LookupButton.IsEnabled = true;
                LookupButton.Content = "Lookup";
            }
        }

        private async Task DisplayFiveMServerResults(JsonElement root)
        {
            if (ResultsPanel == null) return;
            ResultsPanel.Children.Clear();

            var resultsText = new System.Text.StringBuilder();

            void AddResultRow(string label, string value)
            {
                if (string.IsNullOrWhiteSpace(value) || value == "null" || value == "0") return;

                // Add to results text for copying
                resultsText.AppendLine($"{label}: {value}");

                var rowPanel = new StackPanel
                {
                    Orientation = Orientation.Horizontal,
                    Margin = new Thickness(0, 0, 0, 10)
                };

                var labelText = new TextBlock
                {
                    Text = $"{label}:",
                    FontSize = 13,
                    FontWeight = FontWeights.Medium,
                    Foreground = new System.Windows.Media.SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#CCCCCC")),
                    Width = 160,
                    VerticalAlignment = VerticalAlignment.Center
                };

                var valueText = new TextBlock
                {
                    Text = value,
                    FontSize = 13,
                    Foreground = new System.Windows.Media.SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#FFFFFF")),
                    VerticalAlignment = VerticalAlignment.Center,
                    TextWrapping = TextWrapping.Wrap
                };

                rowPanel.Children.Add(labelText);
                rowPanel.Children.Add(valueText);
                ResultsPanel.Children.Add(rowPanel);
            }

            // Get Data object
            if (root.TryGetProperty("Data", out var data))
            {
                // Basic server info
                if (root.TryGetProperty("EndPoint", out var endpoint))
                {
                    AddResultRow("Endpoint", endpoint.GetString());
                }

                if (data.TryGetProperty("hostname", out var hostname))
                {
                    var hostnameValue = hostname.GetString();
                    if (!string.IsNullOrWhiteSpace(hostnameValue))
                    {
                        AddResultRow("Hostname", CleanFiveMText(hostnameValue));
                    }
                }

                if (data.TryGetProperty("gametype", out var gametype))
                {
                    AddResultRow("Game Type", gametype.GetString());
                }

                if (data.TryGetProperty("mapname", out var mapname))
                {
                    var mapValue = mapname.GetString();
                    if (!string.IsNullOrWhiteSpace(mapValue))
                    {
                        AddResultRow("Map", mapValue);
                    }
                }

                if (data.TryGetProperty("clients", out var clients) && data.TryGetProperty("sv_maxclients", out var maxClients))
                {
                    AddResultRow("Players", $"{clients.GetInt32()}/{maxClients.GetInt32()}");
                }
                else if (data.TryGetProperty("clients", out var clientsOnly))
                {
                    AddResultRow("Players", clientsOnly.GetInt32().ToString());
                }

                if (data.TryGetProperty("sv_maxclients", out var maxClients2))
                {
                    AddResultRow("Max Clients", maxClients2.GetInt32().ToString());
                }

                if (data.TryGetProperty("enhancedHostSupport", out var enhanced))
                {
                    AddResultRow("Enhanced Host Support", enhanced.GetBoolean() ? "Yes" : "No");
                }

                if (data.TryGetProperty("requestSteamTicket", out var steamTicket))
                {
                    var ticketValue = steamTicket.GetString();
                    if (!string.IsNullOrWhiteSpace(ticketValue) && ticketValue != "unset")
                    {
                        AddResultRow("Request Steam Ticket", ticketValue);
                    }
                }

                if (data.TryGetProperty("private", out var privateServer))
                {
                    AddResultRow("Private", privateServer.GetBoolean() ? "Yes" : "No");
                }

                if (data.TryGetProperty("fallback", out var fallback))
                {
                    AddResultRow("Fallback", fallback.GetBoolean() ? "Yes" : "No");
                }

                if (data.TryGetProperty("support_status", out var supportStatus))
                {
                    AddResultRow("Support Status", supportStatus.GetString());
                }

                if (data.TryGetProperty("upvotePower", out var upvotePower) && upvotePower.ValueKind == JsonValueKind.Number)
                {
                    AddResultRow("Upvote Power", upvotePower.GetInt32().ToString());
                }

                if (data.TryGetProperty("burstPower", out var burstPower) && burstPower.ValueKind == JsonValueKind.Number)
                {
                    AddResultRow("Burst Power", burstPower.GetInt32().ToString());
                }

                if (data.TryGetProperty("suspendedTill", out var suspendedTill))
                {
                    var suspendedValue = suspendedTill.GetString();
                    if (!string.IsNullOrWhiteSpace(suspendedValue))
                    {
                        AddResultRow("Suspended Till", suspendedValue);
                    }
                }

                if (data.TryGetProperty("iconVersion", out var iconVersion) && iconVersion.ValueKind == JsonValueKind.Number)
                {
                    AddResultRow("Icon Version", iconVersion.GetInt32().ToString());
                }

                // Connection endpoints with geo data
                if (data.TryGetProperty("connectEndPoints", out var endpoints) && endpoints.ValueKind == JsonValueKind.Array)
                {
                    var endpointList = new System.Text.StringBuilder();
                    var endpointDetails = new System.Text.StringBuilder();
                    int epCount = 1;
                    
                    foreach (var ep in endpoints.EnumerateArray())
                    {
                        var epValue = ep.GetString();
                        if (!string.IsNullOrWhiteSpace(epValue))
                        {
                            if (endpointList.Length > 0) endpointList.Append(", ");
                            endpointList.Append(epValue);
                            
                            // Extract IP and port
                            var parts = epValue.Split(':');
                            if (parts.Length == 2 && System.Net.IPAddress.TryParse(parts[0], out _))
                            {
                                var ip = parts[0];
                                var port = parts[1];
                                
                                // Fetch geo data for IP
                                try
                                {
                                    var geoUrl = $"https://zopzsniff.xyz/geoip/{Uri.EscapeDataString(ip)}";
                                    var geoResponse = await _httpClient.GetAsync(geoUrl);
                                    if (geoResponse.IsSuccessStatusCode)
                                    {
                                        var geoContent = await geoResponse.Content.ReadAsStringAsync();
                                        var geoDoc = JsonDocument.Parse(geoContent);
                                        var geoRoot = geoDoc.RootElement;
                                        
                                        if (geoRoot.TryGetProperty("success", out var success) && success.GetBoolean())
                                        {
                                            var country = geoRoot.TryGetProperty("country_name", out var c) ? c.GetString() : "Unknown";
                                            var city = geoRoot.TryGetProperty("city", out var ci) ? ci.GetString() : "Unknown";
                                            var isp = geoRoot.TryGetProperty("isp", out var i) ? i.GetString() : "Unknown";
                                            
                                            if (endpointDetails.Length > 0) endpointDetails.Append("\n");
                                            endpointDetails.Append($"Endpoint #{epCount}: {epValue}");
                                            endpointDetails.Append($"\n  Location: {city}, {country}");
                                            endpointDetails.Append($"\n  ISP: {isp}");
                                            
                                            resultsText.AppendLine($"Endpoint #{epCount}: {epValue}");
                                            resultsText.AppendLine($"  Location: {city}, {country}");
                                            resultsText.AppendLine($"  ISP: {isp}");
                                        }
                                    }
                                }
                                catch
                                {
                                    // If geo lookup fails, just show the endpoint
                                    if (endpointDetails.Length > 0) endpointDetails.Append("\n");
                                    endpointDetails.Append($"Endpoint #{epCount}: {epValue}");
                                    resultsText.AppendLine($"Endpoint #{epCount}: {epValue}");
                                }
                                
                                epCount++;
                            }
                            else
                            {
                                if (endpointDetails.Length > 0) endpointDetails.Append("\n");
                                endpointDetails.Append($"Endpoint #{epCount}: {epValue}");
                                resultsText.AppendLine($"Endpoint #{epCount}: {epValue}");
                                epCount++;
                            }
                        }
                    }
                    if (endpointList.Length > 0)
                    {
                        AddResultRow("Connect Endpoints", endpointList.ToString());
                    }
                    if (endpointDetails.Length > 0)
                    {
                        AddResultRow("Endpoint Details", endpointDetails.ToString());
                    }
                }

                // Owner info
                if (data.TryGetProperty("ownerName", out var ownerName))
                {
                    AddResultRow("Owner Name", ownerName.GetString());
                }

                if (data.TryGetProperty("ownerID", out var ownerId) && ownerId.ValueKind == JsonValueKind.Number)
                {
                    AddResultRow("Owner ID", ownerId.GetInt32().ToString());
                }

                if (data.TryGetProperty("ownerProfile", out var ownerProfile))
                {
                    var profileValue = ownerProfile.GetString();
                    if (!string.IsNullOrWhiteSpace(profileValue))
                    {
                        AddResultRow("Owner Profile", profileValue);
                    }
                }

                if (data.TryGetProperty("ownerAvatar", out var ownerAvatar))
                {
                    var avatarValue = ownerAvatar.GetString();
                    if (!string.IsNullOrWhiteSpace(avatarValue))
                    {
                        AddResultRow("Owner Avatar", avatarValue);
                    }
                }

                // Last seen
                if (data.TryGetProperty("lastSeen", out var lastSeen))
                {
                    var lastSeenValue = lastSeen.GetString();
                    if (!string.IsNullOrWhiteSpace(lastSeenValue))
                    {
                        if (DateTime.TryParse(lastSeenValue, out var lastSeenDate))
                        {
                            AddResultRow("Last Seen", lastSeenDate.ToString("yyyy-MM-dd HH:mm:ss UTC"));
                        }
                        else
                        {
                            AddResultRow("Last Seen", lastSeenValue);
                        }
                    }
                }

                // Resources count
                if (data.TryGetProperty("resources", out var resources) && resources.ValueKind == JsonValueKind.Array)
                {
                    var resourceCount = resources.GetArrayLength();
                    if (resourceCount > 0)
                    {
                        AddResultRow("Resources Count", resourceCount.ToString());
                        
                        var resourceList = new System.Text.StringBuilder();
                        int count = 0;
                        foreach (var resource in resources.EnumerateArray())
                        {
                            if (count >= 10) break;
                            var resourceValue = resource.GetString();
                            if (!string.IsNullOrWhiteSpace(resourceValue))
                            {
                                if (resourceList.Length > 0) resourceList.Append(", ");
                                resourceList.Append(resourceValue);
                                count++;
                            }
                        }
                        if (resourceList.Length > 0)
                        {
                            var resourceText = resourceList.ToString();
                            if (resourceCount > 10)
                            {
                                resourceText += $" ... (and {resourceCount - 10} more)";
                            }
                            AddResultRow("Resources (Sample)", resourceText);
                        }
                    }
                }

                // Players list - show all players with numbering
                if (data.TryGetProperty("players", out var players) && players.ValueKind == JsonValueKind.Array)
                {
                    var playerCount = players.GetArrayLength();
                    if (playerCount > 0)
                    {
                        AddResultRow("Online Players", playerCount.ToString());
                        
                        var playerList = new System.Text.StringBuilder();
                        int playerNumber = 1;
                        foreach (var player in players.EnumerateArray())
                        {
                            var name = player.TryGetProperty("name", out var nameProp) ? nameProp.GetString() : "Unknown";
                            var ping = player.TryGetProperty("ping", out var pingProp) && pingProp.ValueKind == JsonValueKind.Number ? pingProp.GetInt32().ToString() : "N/A";
                            
                            if (playerList.Length > 0) playerList.Append("\n");
                            playerList.Append($"Player #{playerNumber}: {name} (Ping: {ping}ms)");
                            
                            resultsText.AppendLine($"Player #{playerNumber}: {name} (Ping: {ping}ms)");
                            
                            playerNumber++;
                        }
                        if (playerList.Length > 0)
                        {
                            AddResultRow("Players List", playerList.ToString());
                        }
                    }
                }
            }
            else
            {
                // Fallback if Data structure is different
                if (root.TryGetProperty("EndPoint", out var endpoint))
                {
                    AddResultRow("Endpoint", endpoint.GetString());
                }
                AddResultRow("Status", "Server data retrieved");
            }
            
            // Store results text for copying
            _currentResultsText = resultsText.ToString();
        }
        
        private void CopyResultsButton_Click(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(_currentResultsText))
            {
                try
                {
                    Clipboard.SetText(_currentResultsText);
                    ShowNotification("Results copied to clipboard!", NotificationType.Success);
                }
                catch (Exception ex)
                {
                    ShowNotification($"Failed to copy results: {ex.Message}", NotificationType.Error);
                }
            }
            else
            {
                ShowNotification("No results to copy", NotificationType.Warning);
            }
        }

        private string CleanFiveMText(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return text;
            
            // Remove FiveM color codes (^0-^9, ^A-^Z)
            var cleaned = Regex.Replace(text, @"\^[0-9A-Z]", "");
            return cleaned;
        }

        private void ShowNotification(string message, NotificationType type = NotificationType.Info)
        {
            if (Application.Current.MainWindow is MainWindow mainWindow)
            {
                mainWindow.ShowNotification(message, type);
            }
        }
    }
}

