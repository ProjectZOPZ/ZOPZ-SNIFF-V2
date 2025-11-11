using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace ZOPZ_Panel
{
    /// <summary>
    /// Interaction logic for DashboardView.xaml
    /// </summary>
    public partial class DashboardView : UserControl
    {
        private readonly HttpClient _httpClient;
        private readonly string _logsFilePath;
        private readonly string _newsFilePath;
        private readonly ObservableCollection<AttackLogEntry> _recentLogs;
        private readonly List<PastedNewsItem> _pastedNewsItems;
        private System.Windows.Threading.DispatcherTimer _autoRefreshTimer;

        public DashboardView()
        {
            InitializeComponent();
            _httpClient = new HttpClient();
            _httpClient.Timeout = TimeSpan.FromSeconds(30);
            _recentLogs = new ObservableCollection<AttackLogEntry>();
            RecentLogsDataGrid.ItemsSource = _recentLogs;
            _pastedNewsItems = new List<PastedNewsItem>();

            // Set logs file path in AppData
            var appDataPath = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            var appFolder = Path.Combine(appDataPath, "ZOPZ Panel");
            Directory.CreateDirectory(appFolder);
            _logsFilePath = Path.Combine(appFolder, "attack_logs.json");
            _newsFilePath = Path.Combine(appFolder, "pasted_news.json");

            // Setup auto-refresh timer (every 30 seconds)
            _autoRefreshTimer = new System.Windows.Threading.DispatcherTimer
            {
                Interval = TimeSpan.FromSeconds(30)
            };
            _autoRefreshTimer.Tick += AutoRefreshTimer_Tick;
            _autoRefreshTimer.Start();

            // Load data when view loads
            Loaded += DashboardView_Loaded;
        }

        private async void DashboardView_Loaded(object sender, RoutedEventArgs e)
        {
            LoadWelcomeMessage();
            LoadRecentLogs();
            CalculateMostUsedMethod();
            LoadPastedNews();
            await LoadNews();
        }

        private void LoadWelcomeMessage()
        {
            try
            {
                var settings = SettingsView.LoadSettings();
                var username = settings.Username?.Trim() ?? "User";
                var timeOfDay = GetTimeOfDay();
                
                WelcomeTextBlock.Text = $"Welcome back, {timeOfDay}!";
                UsernameTextBlock.Text = username;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading welcome message: {ex.Message}");
                WelcomeTextBlock.Text = "Welcome back!";
                UsernameTextBlock.Text = "User";
            }
        }

        private string GetTimeOfDay()
        {
            var hour = DateTime.Now.Hour;
            if (hour < 12)
                return "Good Morning";
            else if (hour < 17)
                return "Good Afternoon";
            else
                return "Good Evening";
        }

        private void LoadRecentLogs()
        {
            try
            {
                if (File.Exists(_logsFilePath))
                {
                    var jsonContent = File.ReadAllText(_logsFilePath);
                    var logs = JsonSerializer.Deserialize<List<AttackLogEntry>>(jsonContent);
                    
                    if (logs != null && logs.Count > 0)
                    {
                        // Get the 10 most recent logs
                        var recentLogs = logs.OrderByDescending(l => l.Date)
                                            .ThenByDescending(l => 
                                            {
                                                // Try to parse time if available
                                                if (DateTime.TryParse($"{l.Date} {l.Time}", out var dateTime))
                                                    return dateTime;
                                                return DateTime.MinValue;
                                            })
                                            .Take(10)
                                            .ToList();

                        _recentLogs.Clear();
                        foreach (var log in recentLogs)
                        {
                            _recentLogs.Add(log);
                        }

                        // Update total attacks count
                        TotalAttacksTextBlock.Text = logs.Count.ToString();
                    }
                    else
                    {
                        TotalAttacksTextBlock.Text = "0";
                    }
                }
                else
                {
                    TotalAttacksTextBlock.Text = "0";
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading recent logs: {ex.Message}");
                TotalAttacksTextBlock.Text = "0";
            }
        }

        private void CalculateMostUsedMethod()
        {
            try
            {
                if (File.Exists(_logsFilePath))
                {
                    var jsonContent = File.ReadAllText(_logsFilePath);
                    var logs = JsonSerializer.Deserialize<List<AttackLogEntry>>(jsonContent);
                    
                    if (logs != null && logs.Count > 0)
                    {
                        var methodGroups = logs
                            .Where(l => !string.IsNullOrWhiteSpace(l.Method))
                            .GroupBy(l => l.Method.ToUpper())
                            .OrderByDescending(g => g.Count())
                            .ToList();

                        if (methodGroups.Count > 0)
                        {
                            var mostUsed = methodGroups.First();
                            MostUsedMethodTextBlock.Text = mostUsed.Key;
                            MostUsedMethodCountTextBlock.Text = $"{mostUsed.Count()} attacks";
                        }
                        else
                        {
                            MostUsedMethodTextBlock.Text = "N/A";
                            MostUsedMethodCountTextBlock.Text = "No data";
                        }
                    }
                    else
                    {
                        MostUsedMethodTextBlock.Text = "N/A";
                        MostUsedMethodCountTextBlock.Text = "No attacks yet";
                    }
                }
                else
                {
                    MostUsedMethodTextBlock.Text = "N/A";
                    MostUsedMethodCountTextBlock.Text = "No attacks yet";
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error calculating most used method: {ex.Message}");
                MostUsedMethodTextBlock.Text = "N/A";
                MostUsedMethodCountTextBlock.Text = "Error";
            }
        }

        private void LoadPastedNews()
        {
            try
            {
                if (File.Exists(_newsFilePath))
                {
                    var jsonContent = File.ReadAllText(_newsFilePath);
                    var pastedNews = JsonSerializer.Deserialize<List<PastedNewsItem>>(jsonContent);
                    
                    if (pastedNews != null && pastedNews.Count > 0)
                    {
                        _pastedNewsItems.Clear();
                        _pastedNewsItems.AddRange(pastedNews.OrderByDescending(n => n.DateAdded).Take(10));
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading pasted news: {ex.Message}");
            }
        }

        private void SavePastedNews()
        {
            try
            {
                var options = new JsonSerializerOptions { WriteIndented = true };
                var jsonContent = JsonSerializer.Serialize(_pastedNewsItems, options);
                File.WriteAllText(_newsFilePath, jsonContent);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error saving pasted news: {ex.Message}");
            }
        }


        private string FormatJsonContent(string content)
        {
            try
            {
                // Try to parse as JSON
                var jsonDoc = JsonDocument.Parse(content);
                
                // Format JSON nicely
                var options = new JsonSerializerOptions
                {
                    WriteIndented = true
                };
                
                using (var stream = new MemoryStream())
                {
                    using (var writer = new Utf8JsonWriter(stream, new JsonWriterOptions { Indented = true }))
                    {
                        jsonDoc.WriteTo(writer);
                    }
                    return System.Text.Encoding.UTF8.GetString(stream.ToArray());
                }
            }
            catch
            {
                // Not JSON or invalid JSON, return as-is
                return content;
            }
        }

        private async void AutoRefreshTimer_Tick(object sender, EventArgs e)
        {
            // Auto-refresh items that have URLs
            foreach (var item in _pastedNewsItems.Where(x => !string.IsNullOrWhiteSpace(x.Url)))
            {
                try
                {
                    var response = await _httpClient.GetAsync(item.Url);
                    if (response.IsSuccessStatusCode)
                    {
                        var newContent = await response.Content.ReadAsStringAsync();
                        if (!string.IsNullOrWhiteSpace(newContent))
                        {
                            // Format JSON if applicable
                            newContent = FormatJsonContent(newContent);
                            
                            // Only update if content changed
                            if (item.Content != newContent)
                            {
                                item.Content = newContent;
                                item.DateAdded = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " (auto-refreshed)";
                                SavePastedNews();
                            }
                        }
                    }
                }
                catch
                {
                    // Silently fail for auto-refresh
                }
            }
            
            // Refresh news from updates.json URL
            await LoadNews();
        }

        private void RefreshNewsDisplay()
        {
            // This method is kept for compatibility but no longer displays pasted items
            // News is now loaded from updates.json URL only
        }

        private async Task LoadNews()
        {
            try
            {
                // Load updates from zopzsniff.xyz
                var updatesUrl = "https://zopzsniff.xyz/assets/zopzfiles/updates.json";
                var response = await _httpClient.GetAsync(updatesUrl);
                
                if (response.IsSuccessStatusCode)
                {
                    var jsonContent = await response.Content.ReadAsStringAsync();
                    var options = new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    };
                    
                    try
                    {
                        var updatesData = JsonSerializer.Deserialize<UpdatesJsonResponse>(jsonContent, options);
                        
                        if (updatesData != null)
                        {
                            await Application.Current.Dispatcher.InvokeAsync(() =>
                            {
                                NewsItemsPanel.Children.Clear();
                                
                                // Show updates.json content
                                var updatesCard = CreateUpdatesCard(updatesData);
                                NewsItemsPanel.Children.Add(updatesCard);
                            });
                            return;
                        }
                    }
                    catch (JsonException)
                    {
                        // If JSON parsing fails, try old API format
                        var newsResponse = JsonSerializer.Deserialize<NewsApiResponse>(jsonContent, options);
                        if (newsResponse?.Success == true && newsResponse.Data != null && newsResponse.Data.Count > 0)
                        {
                            await Application.Current.Dispatcher.InvokeAsync(() =>
                            {
                                NewsItemsPanel.Children.Clear();
                                
                                foreach (var newsItem in newsResponse.Data.Take(5))
                                {
                                    var newsCard = CreateNewsCard(newsItem);
                                    NewsItemsPanel.Children.Add(newsCard);
                                }
                            });
                            return;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading news from API: {ex.Message}");
            }

            // Fallback: Show placeholder
            await Application.Current.Dispatcher.InvokeAsync(() =>
            {
                NewsItemsPanel.Children.Clear();
                var placeholderCard = CreatePlaceholderNewsCard();
                NewsItemsPanel.Children.Add(placeholderCard);
            });
        }

        private Border CreateNewsCard(NewsItem newsItem)
        {
            var card = new Border
            {
                Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#1A1A1A")),
                CornerRadius = new CornerRadius(4),
                Padding = new Thickness(12),
                Margin = new Thickness(0, 0, 0, 12),
                BorderThickness = new Thickness(1),
                BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#2A2A2A"))
            };

            var stackPanel = new StackPanel();

            if (!string.IsNullOrWhiteSpace(newsItem.Title))
            {
                var titleBlock = new TextBlock
                {
                    Text = newsItem.Title,
                    FontSize = 14,
                    FontWeight = FontWeights.SemiBold,
                    Foreground = new SolidColorBrush(Colors.White),
                    TextWrapping = TextWrapping.Wrap,
                    Margin = new Thickness(0, 0, 0, 6)
                };
                stackPanel.Children.Add(titleBlock);
            }

            if (!string.IsNullOrWhiteSpace(newsItem.Content))
            {
                var contentBlock = new TextBlock
                {
                    Text = newsItem.Content,
                    FontSize = 12,
                    Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#CCCCCC")),
                    TextWrapping = TextWrapping.Wrap,
                    Margin = new Thickness(0, 0, 0, 4)
                };
                stackPanel.Children.Add(contentBlock);
            }

            if (!string.IsNullOrWhiteSpace(newsItem.Date))
            {
                var dateBlock = new TextBlock
                {
                    Text = newsItem.Date,
                    FontSize = 10,
                    Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#888888")),
                    HorizontalAlignment = HorizontalAlignment.Right
                };
                stackPanel.Children.Add(dateBlock);
            }

            card.Child = stackPanel;
            return card;
        }

        private Border CreatePastedNewsCard(PastedNewsItem pastedItem)
        {
            var card = new Border
            {
                Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#1A1A1A")),
                CornerRadius = new CornerRadius(4),
                Padding = new Thickness(12),
                Margin = new Thickness(0, 0, 0, 12),
                BorderThickness = new Thickness(1),
                BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#2A2A2A"))
            };

            var grid = new Grid();
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            var stackPanel = new StackPanel();
            Grid.SetColumn(stackPanel, 0);

            var contentBlock = new TextBlock
            {
                Text = pastedItem.Content,
                FontSize = 12,
                Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#CCCCCC")),
                TextWrapping = TextWrapping.Wrap,
                Margin = new Thickness(0, 0, 8, 0),
                MaxHeight = 150
            };
            stackPanel.Children.Add(contentBlock);

            // Add URL link if available
            if (!string.IsNullOrWhiteSpace(pastedItem.Url))
            {
                var urlTextBlock = new TextBlock
                {
                    Text = $"🔗 {pastedItem.Url}",
                    FontSize = 11,
                    Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#2196F3")),
                    TextWrapping = TextWrapping.Wrap,
                    Margin = new Thickness(0, 6, 0, 0),
                    Cursor = System.Windows.Input.Cursors.Hand,
                    TextDecorations = System.Windows.TextDecorations.Underline
                };
                
                urlTextBlock.MouseLeftButtonDown += (s, e) =>
                {
                    try
                    {
                        System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                        {
                            FileName = pastedItem.Url,
                            UseShellExecute = true
                        });
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine($"Error opening URL: {ex.Message}");
                    }
                };
                
                stackPanel.Children.Add(urlTextBlock);
            }

            if (!string.IsNullOrWhiteSpace(pastedItem.DateAdded))
            {
                var dateBlock = new TextBlock
                {
                    Text = pastedItem.DateAdded,
                    FontSize = 10,
                    Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#888888")),
                    Margin = new Thickness(0, 4, 0, 0)
                };
                stackPanel.Children.Add(dateBlock);
            }

            grid.Children.Add(stackPanel);

            // Button panel for actions
            var buttonPanel = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                HorizontalAlignment = HorizontalAlignment.Right,
                VerticalAlignment = VerticalAlignment.Top
            };
            Grid.SetColumn(buttonPanel, 1);

            // Refresh button (if URL exists)
            if (!string.IsNullOrWhiteSpace(pastedItem.Url))
            {
                var refreshButton = new Button
                {
                    Content = "↻",
                    FontSize = 14,
                    FontWeight = FontWeights.Bold,
                    Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#2196F3")),
                    Background = new SolidColorBrush(Colors.Transparent),
                    BorderThickness = new Thickness(0),
                    Padding = new Thickness(4),
                    Cursor = System.Windows.Input.Cursors.Hand,
                    ToolTip = "Refresh from URL"
                };
                
                refreshButton.Click += async (s, e) =>
                {
                    try
                    {
                        var response = await _httpClient.GetAsync(pastedItem.Url);
                        if (response.IsSuccessStatusCode)
                        {
                            var newContent = await response.Content.ReadAsStringAsync();
                            if (!string.IsNullOrWhiteSpace(newContent))
                            {
                                // Format JSON if applicable
                                newContent = FormatJsonContent(newContent);
                                pastedItem.Content = newContent;
                                pastedItem.DateAdded = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                                SavePastedNews();
                                RefreshNewsDisplay();
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine($"Error refreshing from URL: {ex.Message}");
                    }
                };
                
                buttonPanel.Children.Add(refreshButton);
            }

            // Delete button
            var deleteButton = new Button
            {
                Content = "×",
                FontSize = 18,
                FontWeight = FontWeights.Bold,
                Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#F44336")),
                Background = new SolidColorBrush(Colors.Transparent),
                BorderThickness = new Thickness(0),
                Padding = new Thickness(4),
                Cursor = System.Windows.Input.Cursors.Hand,
                ToolTip = "Delete"
            };
            
            deleteButton.Click += (s, e) =>
            {
                _pastedNewsItems.Remove(pastedItem);
                SavePastedNews();
                RefreshNewsDisplay();
            };
            
            buttonPanel.Children.Add(deleteButton);
            grid.Children.Add(buttonPanel);
            card.Child = grid;
            return card;
        }

        private Border CreateUpdatesCard(UpdatesJsonResponse updates)
        {
            var card = new Border
            {
                Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#1A1A1A")),
                CornerRadius = new CornerRadius(4),
                Padding = new Thickness(12),
                Margin = new Thickness(0, 0, 0, 12),
                BorderThickness = new Thickness(1),
                BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#2A2A2A"))
            };

            var stackPanel = new StackPanel();

            // Title
            if (!string.IsNullOrWhiteSpace(updates.Title))
            {
                var titleBlock = new TextBlock
                {
                    Text = updates.Title,
                    FontSize = 16,
                    FontWeight = FontWeights.Bold,
                    Foreground = new SolidColorBrush(Colors.White),
                    TextWrapping = TextWrapping.Wrap,
                    Margin = new Thickness(0, 0, 0, 8)
                };
                stackPanel.Children.Add(titleBlock);
            }

            // Status badge
            if (!string.IsNullOrWhiteSpace(updates.Status))
            {
                var statusColor = updates.Status.ToLower() == "online" 
                    ? new SolidColorBrush((Color)ColorConverter.ConvertFromString("#4CAF50"))
                    : new SolidColorBrush((Color)ColorConverter.ConvertFromString("#F44336"));
                
                var statusBlock = new TextBlock
                {
                    Text = $"● {updates.Status.ToUpper()}",
                    FontSize = 12,
                    FontWeight = FontWeights.SemiBold,
                    Foreground = statusColor,
                    Margin = new Thickness(0, 0, 0, 8)
                };
                stackPanel.Children.Add(statusBlock);
            }

            // Message
            if (!string.IsNullOrWhiteSpace(updates.Message))
            {
                var messageBlock = new TextBlock
                {
                    Text = updates.Message,
                    FontSize = 13,
                    Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#CCCCCC")),
                    TextWrapping = TextWrapping.Wrap,
                    Margin = new Thickness(0, 0, 0, 12)
                };
                stackPanel.Children.Add(messageBlock);
            }

            // Updates list
            if (updates.Updates != null && updates.Updates.Count > 0)
            {
                var updatesTitle = new TextBlock
                {
                    Text = "Recent Updates:",
                    FontSize = 12,
                    FontWeight = FontWeights.SemiBold,
                    Foreground = new SolidColorBrush(Colors.White),
                    Margin = new Thickness(0, 0, 0, 6)
                };
                stackPanel.Children.Add(updatesTitle);

                foreach (var update in updates.Updates.Take(3))
                {
                    var updatePanel = new StackPanel
                    {
                        Orientation = Orientation.Horizontal,
                        Margin = new Thickness(0, 0, 0, 4)
                    };

                    var bullet = new TextBlock
                    {
                        Text = "• ",
                        FontSize = 12,
                        Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#2196F3")),
                        Margin = new Thickness(0, 0, 6, 0)
                    };
                    updatePanel.Children.Add(bullet);

                    var updateText = new TextBlock
                    {
                        Text = update.Text,
                        FontSize = 11,
                        Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#CCCCCC")),
                        TextWrapping = TextWrapping.Wrap
                    };
                    updatePanel.Children.Add(updateText);

                    if (!string.IsNullOrWhiteSpace(update.Time))
                    {
                        var timeText = new TextBlock
                        {
                            Text = $" ({update.Time})",
                            FontSize = 10,
                            Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#888888"))
                        };
                        updatePanel.Children.Add(timeText);
                    }

                    stackPanel.Children.Add(updatePanel);
                }
            }

            // Stats
            if (updates.Stats != null)
            {
                var statsPanel = new StackPanel
                {
                    Orientation = Orientation.Horizontal,
                    Margin = new Thickness(0, 12, 0, 0),
                    HorizontalAlignment = HorizontalAlignment.Left
                };

                if (updates.Stats.Users > 0)
                {
                    var usersText = new TextBlock
                    {
                        Text = $"👥 {updates.Stats.Users}",
                        FontSize = 11,
                        Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#2196F3")),
                        Margin = new Thickness(0, 0, 12, 0)
                    };
                    statsPanel.Children.Add(usersText);
                }

                if (updates.Stats.Attacks > 0)
                {
                    var attacksText = new TextBlock
                    {
                        Text = $"⚔️ {updates.Stats.Attacks}",
                        FontSize = 11,
                        Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#2196F3")),
                        Margin = new Thickness(0, 0, 12, 0)
                    };
                    statsPanel.Children.Add(attacksText);
                }

                if (!string.IsNullOrWhiteSpace(updates.Stats.Uptime))
                {
                    var uptimeText = new TextBlock
                    {
                        Text = $"📊 {updates.Stats.Uptime}",
                        FontSize = 11,
                        Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#2196F3"))
                    };
                    statsPanel.Children.Add(uptimeText);
                }

                if (statsPanel.Children.Count > 0)
                {
                    stackPanel.Children.Add(statsPanel);
                }
            }

            // Timestamp
            if (!string.IsNullOrWhiteSpace(updates.Timestamp))
            {
                var timestampBlock = new TextBlock
                {
                    Text = updates.Timestamp,
                    FontSize = 10,
                    Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#888888")),
                    Margin = new Thickness(0, 8, 0, 0),
                    HorizontalAlignment = HorizontalAlignment.Right
                };
                stackPanel.Children.Add(timestampBlock);
            }

            card.Child = stackPanel;
            return card;
        }

        private Border CreatePlaceholderNewsCard()
        {
            var card = new Border
            {
                Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#1A1A1A")),
                CornerRadius = new CornerRadius(4),
                Padding = new Thickness(12),
                Margin = new Thickness(0, 0, 0, 12),
                BorderThickness = new Thickness(1),
                BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#2A2A2A"))
            };

            var stackPanel = new StackPanel();
            
            var titleBlock = new TextBlock
            {
                Text = "No news available",
                FontSize = 14,
                FontWeight = FontWeights.SemiBold,
                Foreground = new SolidColorBrush(Colors.White),
                TextWrapping = TextWrapping.Wrap,
                Margin = new Thickness(0, 0, 0, 6)
            };
            stackPanel.Children.Add(titleBlock);

            var contentBlock = new TextBlock
            {
                Text = "Loading updates from server...",
                FontSize = 12,
                Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#CCCCCC")),
                TextWrapping = TextWrapping.Wrap
            };
            stackPanel.Children.Add(contentBlock);

            card.Child = stackPanel;
            return card;
        }

        public void RefreshDashboard()
        {
            LoadWelcomeMessage();
            LoadRecentLogs();
            CalculateMostUsedMethod();
            LoadPastedNews();
            RefreshNewsDisplay();
            _ = LoadNews();
        }
    }

    // News API Response Models
    public class NewsApiResponse
    {
        [JsonPropertyName("success")]
        public bool Success { get; set; }

        [JsonPropertyName("data")]
        public List<NewsItem> Data { get; set; } = new();
    }

    public class NewsItem
    {
        [JsonPropertyName("title")]
        public string Title { get; set; } = string.Empty;

        [JsonPropertyName("content")]
        public string Content { get; set; } = string.Empty;

        [JsonPropertyName("date")]
        public string Date { get; set; } = string.Empty;

        [JsonPropertyName("link")]
        public string Link { get; set; } = string.Empty;
    }

    public class PastedNewsItem
    {
        public string Content { get; set; } = string.Empty;
        public string Url { get; set; } = string.Empty;
        public string DateAdded { get; set; } = string.Empty;
    }

    // Updates JSON Response Model (from zopzsniff.xyz)
    public class UpdatesJsonResponse
    {
        [JsonPropertyName("title")]
        public string Title { get; set; } = string.Empty;

        [JsonPropertyName("message")]
        public string Message { get; set; } = string.Empty;

        [JsonPropertyName("status")]
        public string Status { get; set; } = string.Empty;

        [JsonPropertyName("timestamp")]
        public string Timestamp { get; set; } = string.Empty;

        [JsonPropertyName("updates")]
        public List<UpdateItem> Updates { get; set; } = new();

        [JsonPropertyName("stats")]
        public UpdateStats Stats { get; set; } = new();
    }

    public class UpdateItem
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("text")]
        public string Text { get; set; } = string.Empty;

        [JsonPropertyName("time")]
        public string Time { get; set; } = string.Empty;
    }

    public class UpdateStats
    {
        [JsonPropertyName("users")]
        public int Users { get; set; }

        [JsonPropertyName("attacks")]
        public int Attacks { get; set; }

        [JsonPropertyName("uptime")]
        public string Uptime { get; set; } = string.Empty;
    }
}

