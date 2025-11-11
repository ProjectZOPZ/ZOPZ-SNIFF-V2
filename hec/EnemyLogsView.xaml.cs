using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;

namespace ZOPZ_Panel
{
    public partial class EnemyLogsView : UserControl
    {
        private readonly HttpClient _httpClient = new() { Timeout = TimeSpan.FromSeconds(10) };
        private readonly ObservableCollection<EnemyLogEntry> _enemyLogs = new();
        private readonly CollectionViewSource _collectionViewSource = new();

        public EnemyLogsView()
        {
            InitializeComponent();

            _collectionViewSource.Source = _enemyLogs;
            EnemyLogsDataGrid.ItemsSource = _collectionViewSource.View;
            
            // Set up filtering
            _collectionViewSource.Filter += CollectionViewSource_Filter;

            Loaded += async (_, _) => await InitializeAsync();
        }
        
        private void CollectionViewSource_Filter(object sender, FilterEventArgs e)
        {
            if (e.Item is not EnemyLogEntry entry)
            {
                e.Accepted = false;
                return;
            }

            var searchText = SearchTextBox?.Text?.Trim().ToLowerInvariant() ?? string.Empty;
            if (string.IsNullOrEmpty(searchText))
            {
                e.Accepted = true;
                return;
            }

            e.Accepted = entry.IpAddress.ToLowerInvariant().Contains(searchText) ||
                        entry.Username.ToLowerInvariant().Contains(searchText);
        }

        private async Task InitializeAsync()
        {
            UpdateDataGridBackground();
            SubscribeToSettings();
            await LoadLabelsFromApi();
        }

        private void SubscribeToSettings()
        {
            if (Application.Current.MainWindow is MainWindow main && main._settingsView != null)
                main._settingsView.DataGridBackgroundChanged += (_, _) => UpdateDataGridBackground();
        }

        private void UpdateDataGridBackground()
        {
            try
            {
                var settings = SettingsView.LoadSettings();
                var colorCode = string.IsNullOrWhiteSpace(settings.DataGridBackgroundColor)
                    ? "#141414"
                    : settings.DataGridBackgroundColor;

                EnemyLogsDataGrid.Background = new SolidColorBrush(
                    (Color)ColorConverter.ConvertFromString(colorCode)
                );
            }
            catch
            {
                EnemyLogsDataGrid.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#141414"));
            }
        }

        private async Task LoadLabelsFromApi()
        {
            try
            {
                if (LoadingOverlay != null)
                    LoadingOverlay.Visibility = Visibility.Visible;

                // Load asynchronously without blocking UI
                var json = await _httpClient.GetStringAsync("https://zopzsniff.xyz/api/label/list");
                var response = JsonSerializer.Deserialize<LabelListApiResponse>(json, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                if (response?.Success != true || response.Data == null)
                {
                    ShowNotification("Failed to load labels", NotificationType.Warning);
                    return;
                }

                var entries = response.Data.Select(d => new EnemyLogEntry
                {
                    Username = d.Name,
                    IpAddress = d.Value
                }).ToList();

                // Fast UI update
                _enemyLogs.Clear();
                foreach (var entry in entries)
                    _enemyLogs.Add(entry);

                ShowNotification($"Loaded {_enemyLogs.Count} entries", NotificationType.Success);
            }
            catch (Exception ex)
            {
                ShowNotification($"Error loading labels: {ex.Message}", NotificationType.Error);
            }
            finally
            {
                if (LoadingOverlay != null)
                    LoadingOverlay.Visibility = Visibility.Collapsed;
            }
        }


        private void CopyRowButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (sender is Button btn && btn.Tag is EnemyLogEntry entry)
                {
                    Clipboard.SetText($"{entry.IpAddress}\t{entry.Username}");
                    ShowNotification("Row copied to clipboard", NotificationType.Success);
                }
            }
            catch (Exception ex)
            {
                ShowNotification($"Error copying row: {ex.Message}", NotificationType.Error);
            }
        }

        private async void DeleteRowButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (sender is Button btn && btn.Tag is EnemyLogEntry entry)
                {
                    var result = MessageBox.Show(
                        $"Delete {entry.Username} ({entry.IpAddress})?",
                        "Confirm Delete", MessageBoxButton.YesNo, MessageBoxImage.Question);

                    if (result == MessageBoxResult.Yes)
                    {
                        _enemyLogs.Remove(entry);
                        ShowNotification("Label deleted locally", NotificationType.Success);
                        // TODO: Implement delete API call here
                    }
                }
            }
            catch (Exception ex)
            {
                ShowNotification($"Error deleting row: {ex.Message}", NotificationType.Error);
            }
        }

        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            _collectionViewSource.View?.Refresh();
        }

        private async void CreateNewLabelButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var dialog = new AddLabelDialog
                {
                    Owner = Window.GetWindow(this) ?? Application.Current.MainWindow
                };

                if (dialog.ShowDialog() != true)
                    return;

                if (string.IsNullOrWhiteSpace(dialog.Label))
                {
                    ShowNotification("Please enter a label", NotificationType.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(dialog.IpAddress))
                {
                    ShowNotification("Please enter an IP Address", NotificationType.Warning);
                    return;
                }

                var payload = new { name = dialog.Label, value = dialog.IpAddress };
                var json = JsonSerializer.Serialize(payload);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync("https://zopzsniff.xyz/api/label", content);
                if (response.IsSuccessStatusCode)
                {
                    ShowNotification("Label added successfully!", NotificationType.Success);
                    await LoadLabelsFromApi();
                }
                else
                {
                    ShowNotification($"Failed to add label: {response.StatusCode}", NotificationType.Error);
                }
            }
            catch (Exception ex)
            {
                ShowNotification($"Error adding label: {ex.Message}", NotificationType.Error);
            }
        }

        private void ShowNotification(string message, NotificationType type = NotificationType.Info)
        {
            if (Application.Current.MainWindow is MainWindow main)
                main.ShowNotification(message, type);
        }
    }

    public class EnemyLogEntry
    {
        public string IpAddress { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public string Date { get; set; } = string.Empty;
    }

    public class LabelListApiResponse
    {
        [JsonPropertyName("success")]
        public bool Success { get; set; }

        [JsonPropertyName("message")]
        public string Message { get; set; } = string.Empty;

        [JsonPropertyName("data")]
        public List<LabelData> Data { get; set; } = new();
    }

    public class LabelData
    {
        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;

        [JsonPropertyName("value")]
        public string Value { get; set; } = string.Empty;
    }
}
