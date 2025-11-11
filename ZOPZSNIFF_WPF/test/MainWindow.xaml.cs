using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using NAudio.Dsp;
using NAudio.Wave;
using NAudio.Wave.SampleProviders;
using Newtonsoft.Json;
using DiscordRPC.Logging;

using Button = System.Windows.Controls.Button;

namespace ZOPZMusic
{
    public partial class MainWindow : Window
    {
        private static readonly HttpClient _httpClient = new HttpClient();
        private readonly string apiUrl = "http://73.60.190.161:3000";
        
        private IWavePlayer? outputDevice;
        private WaveStream? reader;
        private Equalizer? equalizer;
        private EqualizerBand[] bands = Array.Empty<EqualizerBand>();
        private int currentSongIndex = -1;
        private TimeSpan totalDuration;
        private bool isUserDragging = false;
        private DispatcherTimer timer = new();
        
        // Discord Rich Presence
        private DiscordRPC.DiscordRpcClient? discordClient;
        private const string DISCORD_CLIENT_ID = "1405899648240979988"; // You'll need to create your own application at https://discord.com/developers/applications

        public ObservableCollection<SongViewModel> Songs { get; set; }
        public ObservableCollection<SongViewModel> LikedSongs { get; set; }
        private ICollectionView songsView;
        private ICollectionView likedSongsView;
        private HashSet<string> likedSongPaths = new HashSet<string>();
        private const string LikedSongsFile = "liked_songs.json";
        private string currentBackgroundImagePath = "";
        
        // Playlist Management
        private PlaylistManager playlistManager = null!;
        private Playlist? currentPlaylist = null;
        private SongViewModel? currentSongForPlaylist = null;

        public MainWindow()
        {
            InitializeComponent();
            Songs = new ObservableCollection<SongViewModel>();
            LikedSongs = new ObservableCollection<SongViewModel>();
            
            // Setup CollectionView for filtering
            songsView = CollectionViewSource.GetDefaultView(Songs);
            songsView.Filter = FilterSongs;
            
            likedSongsView = CollectionViewSource.GetDefaultView(LikedSongs);
            likedSongsView.Filter = FilterLikedSongs;
            
            SongsDataGrid.ItemsSource = songsView;
            LikedSongsList.ItemsSource = likedSongsView;
            
            InitializePlayer();
            InitializeDiscord();
            InitializePlaylists();
            LoadLikedSongsFromFile();
            LoadLikedSongs();

            // Hook sliders to save settings on interaction end for a smoother UX
            HookSliderForSave(Eq1Slider);
            HookSliderForSave(Eq2Slider);
            HookSliderForSave(Eq3Slider);
            HookSliderForSave(Eq4Slider);
            HookSliderForSave(VolumeSlider);
            HookSliderForSave(BackgroundOpacitySlider);
            
            // Handle state changes for rounded corners
            StateChanged += MainWindow_StateChanged;
            
            // Handle closing event to save settings
            Closing += MainWindow_Closing;
        }

        private void HookSliderForSave(Slider? slider)
        {
            if (slider == null) return;
            slider.AddHandler(MouseLeftButtonUpEvent, new MouseButtonEventHandler(Slider_InteractionEnded), true);
            slider.AddHandler(TouchUpEvent, new EventHandler<TouchEventArgs>(Slider_TouchInteractionEnded), true);
            slider.PreviewKeyUp += Slider_PreviewKeyUp; // save when using keyboard arrows/page keys
        }

        private void Slider_InteractionEnded(object sender, MouseButtonEventArgs e)
        {
            if (_isInitializingSettings) return;
            SaveEqualizerSettings();
        }

        private void Slider_TouchInteractionEnded(object? sender, TouchEventArgs e)
        {
            if (_isInitializingSettings) return;
            SaveEqualizerSettings();
        }

        private void Slider_PreviewKeyUp(object sender, KeyEventArgs e)
        {
            // Save when user finishes a keyboard-based adjustment
            if (_isInitializingSettings) return;
            switch (e.Key)
            {
                case Key.Left:
                case Key.Right:
                case Key.Up:
                case Key.Down:
                case Key.PageUp:
                case Key.PageDown:
                case Key.Home:
                case Key.End:
                    SaveEqualizerSettings();
                    break;
            }
        }
        
        private void InitializePlaylists()
        {
            playlistManager = new PlaylistManager();
            PlaylistsList.ItemsSource = playlistManager.Playlists;
            
            // Hide playlist management buttons by default
            AddSongsToPlaylistButton.Visibility = Visibility.Collapsed;
            ManagePlaylistButton.Visibility = Visibility.Collapsed;
        }
        
        private bool FilterSongs(object obj)
        {
            if (string.IsNullOrWhiteSpace(SearchBox.Text))
                return true;
                
            var song = obj as SongViewModel;
            if (song == null) return false;
            
            string searchText = SearchBox.Text.ToLower();
            return song.DisplayName.ToLower().Contains(searchText) ||
                   song.Artist.ToLower().Contains(searchText);
        }
        
        private void MainWindow_StateChanged(object? sender, EventArgs e)
        {
            // Handle window state changes for rounded corners and resize grip
            if (WindowState == WindowState.Maximized)
            {
                // When maximized, adjust window to fit screen perfectly
                BorderThickness = new Thickness(7);
                ResizeGrip.Visibility = Visibility.Collapsed;
            }
            else
            {
                BorderThickness = new Thickness(0);
                ResizeGrip.Visibility = Visibility.Visible;
            }
        }

        private void InitializePlayer()
        {
            // Initialize equalizer bands
            bands = new EqualizerBand[]
            {
                new EqualizerBand { Frequency = 100, Gain = 0f, Bandwidth = 0.8f },
                new EqualizerBand { Frequency = 250, Gain = 0f, Bandwidth = 0.8f },
                new EqualizerBand { Frequency = 1000, Gain = 0f, Bandwidth = 0.8f },
                new EqualizerBand { Frequency = 4000, Gain = 0f, Bandwidth = 0.8f }
            };

            // Setup timer for progress update
            timer = new DispatcherTimer
            {
                Interval = TimeSpan.FromMilliseconds(500)
            };
            timer.Tick += Timer_Tick;

            // Load saved settings
            LoadEqualizerSettings();
        }

        private void InitializeDiscord()
        {
            try
            {
                // Initialize Discord RPC client
                discordClient = new DiscordRPC.DiscordRpcClient(DISCORD_CLIENT_ID);
                
                // Set up logging (optional, for debugging)
                discordClient.Logger = new ConsoleLogger() { Level = LogLevel.Warning };
                
                // Subscribe to events
                discordClient.OnReady += (sender, e) =>
                {
                    Debug.WriteLine($"Discord RPC Ready! User: {e.User.Username}");
                };
                
                discordClient.OnError += (sender, e) =>
                {
                    Debug.WriteLine($"Discord RPC Error: {e.Message}");
                };
                
                // Initialize the connection
                discordClient.Initialize();
                
                // Set initial presence
                discordClient.SetPresence(new DiscordRPC.RichPresence()
                {
                    Details = "Browsing music",
                    State = "Idle",
                    Assets = new DiscordRPC.Assets()
                    {
                        LargeImageKey = "zopz_logo", // You'll need to upload this to Discord Developer Portal
                        LargeImageText = "ZOPZMusic Player"
                    }
                });
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Failed to initialize Discord RPC: {ex.Message}");
                // Don't crash the app if Discord isn't available
                discordClient = null;
            }
        }

        private void UpdateDiscordPresence(SongViewModel song, bool isPaused = false)
        {
            if (discordClient == null || !discordClient.IsInitialized)
                return;

            try
            {
                var presence = new DiscordRPC.RichPresence()
                {
                    Details = song.DisplayName,
                    State = $"by {song.Artist}",
                    Assets = new DiscordRPC.Assets()
                    {
                        LargeImageText = $"{song.Artist} - {song.DisplayName}"
                    }
                };

                // Try to use album art URL if available
                // Note: Discord RPC supports direct URLs for images!
                if (!string.IsNullOrEmpty(song.AlbumImageUrl))
                {
                    try
                    {
                        // Discord RPC can use direct URLs if they're valid HTTP/HTTPS URLs
                        if (song.AlbumImageUrl.StartsWith("http://") || song.AlbumImageUrl.StartsWith("https://"))
                        {
                            presence.Assets.LargeImageKey = song.AlbumImageUrl;
                        }
                        else
                        {
                            // If it's a relative URL, prepend the API base
                            presence.Assets.LargeImageKey = $"{apiUrl}{song.AlbumImageUrl}";
                        }
                    }
                    catch
                    {
                        // Fallback to logo if URL is invalid
                        presence.Assets.LargeImageKey = "zopz_logo";
                    }
                }
                else
                {
                    // No album art, use default logo
                    presence.Assets.LargeImageKey = "zopz_logo";
                    presence.Assets.LargeImageText = "ZOPZMusic Player";
                }

                // Add pause/play icon as small image
                if (isPaused)
                {
                    presence.Assets.SmallImageKey = "pause"; // Upload a pause icon to Discord Developer Portal
                    presence.Assets.SmallImageText = "Paused";
                }
                else
                {
                    presence.Assets.SmallImageKey = "play"; // Upload a play icon to Discord Developer Portal
                    presence.Assets.SmallImageText = "Playing";
                    
                    // Add timestamps for elapsed/remaining time
                    if (reader != null && totalDuration.TotalSeconds > 0)
                    {
                        var now = DateTime.UtcNow;
                        var currentTime = reader.CurrentTime;
                        var remaining = totalDuration - currentTime;
                        
                        presence.Timestamps = new DiscordRPC.Timestamps()
                        {
                            Start = now.Subtract(currentTime),
                            End = now.Add(remaining)
                        };
                    }
                }

                discordClient.SetPresence(presence);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Failed to update Discord presence: {ex.Message}");
            }
        }

        private void ClearDiscordPresence()
        {
            if (discordClient == null || !discordClient.IsInitialized)
                return;

            try
            {
                discordClient.SetPresence(new DiscordRPC.RichPresence()
                {
                    Details = "Browsing music",
                    State = "Idle",
                    Assets = new DiscordRPC.Assets()
                    {
                        LargeImageKey = "zopz_logo",
                        LargeImageText = "ZOPZMusic Player"
                    }
                });
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Failed to clear Discord presence: {ex.Message}");
            }
        }

        private void Timer_Tick(object? sender, EventArgs e)
        {
            if (reader != null && outputDevice != null && outputDevice.PlaybackState == PlaybackState.Playing && !isUserDragging)
            {
                var currentTime = reader.CurrentTime;
                var remaining = totalDuration - currentTime;
                
                ProgressSlider.Value = Math.Min((currentTime.TotalSeconds / totalDuration.TotalSeconds) * 100, 100);
                CurrentTimeText.Text = $"{(int)currentTime.TotalMinutes:D2}:{currentTime.Seconds:D2}";
                TotalTimeText.Text = $"{(int)totalDuration.TotalMinutes:D2}:{totalDuration.Seconds:D2}";
            }
        }

        private async void LoadLikedSongs()
        {
            await LoadSongs("songs", "Liked Songs");
        }

        private async Task LoadSongs(string endpoint, string title)
        {
            PlaylistTitle.Text = title;
            Songs.Clear();
            
            try
            {
                var response = await _httpClient.GetAsync($"{apiUrl}/{endpoint}");
                response.EnsureSuccessStatusCode();
                
                var jsonResponse = await response.Content.ReadAsStringAsync();
                var songs = JsonConvert.DeserializeObject<List<Song>>(jsonResponse);
                
                int index = 1;
                if (songs != null)
                {
                    foreach (var song in songs)
                    {
                        string? albumImageUrl = null;
                        if (!string.IsNullOrEmpty(song.albumImage))
                        {
                            // Handle both absolute and relative paths
                            albumImageUrl = song.albumImage.StartsWith("http") 
                                ? song.albumImage 
                                : $"{apiUrl}{song.albumImage}";
                        }
                        
                        string fullPath = $"{apiUrl}{song.Path}";
                        
                        string artistName = song.Artist ?? ExtractArtist(song.Name ?? "");
                        string songTitle = ExtractSongTitle(song.Name ?? "");
                        
                        var songViewModel = new SongViewModel
                        {
                            Index = index++,
                            Name = song.Name ?? "",
                            DisplayName = songTitle,
                            Path = fullPath,
                            Artist = artistName,
                            AlbumImageUrl = albumImageUrl,
                            Duration = "0:00",
                            IsLiked = likedSongPaths.Contains(fullPath)
                        };
                        
                        Songs.Add(songViewModel);
                        
                        // Add to liked songs if it's liked
                        if (songViewModel.IsLiked && !LikedSongs.Any(s => s.Path == fullPath))
                        {
                            LikedSongs.Add(songViewModel);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading {title.ToLower()}: {ex.Message}\n\nStack: {ex.StackTrace}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private string ExtractArtist(string fileName)
        {
            // Extract artist from filename format "Artist - Title"
            string displayName = Regex.Replace(fileName, @"[\(\[].*?[\)\]]", "").Trim();
            
            // Remove .mp3 extension first
            if (displayName.EndsWith(".mp3", StringComparison.OrdinalIgnoreCase))
                displayName = displayName.Substring(0, displayName.Length - 4);
            
            string[] parts = displayName.Split(new[] { " - " }, 2, StringSplitOptions.None);
            return parts.Length > 1 ? parts[0].Trim() : "Unknown Artist";
        }

        private string ExtractSongTitle(string fileName)
        {
            // Extract song title from filename format "Artist - Title"
            string displayName = fileName;
            
            // Remove .mp3 extension first
            if (displayName.EndsWith(".mp3", StringComparison.OrdinalIgnoreCase))
                displayName = displayName.Substring(0, displayName.Length - 4);
            
            // Remove anything in brackets/parentheses
            displayName = Regex.Replace(displayName, @"[\(\[].*?[\)\]]", "").Trim();
            
            string[] parts = displayName.Split(new[] { " - " }, 2, StringSplitOptions.None);
            return parts.Length > 1 ? parts[1].Trim() : displayName.Trim();
        }

        private async void PlaySong(int index)
        {
            if (index < 0 || index >= Songs.Count) return;

            currentSongIndex = index;
            var song = Songs[index];

            // Update UI - Artist on top, Song name below
            CurrentSongTitle.Text = song.Artist;
            CurrentSongArtist.Text = song.DisplayName;
            PlayPauseButton.Content = "II";
            QueueNowPlaying.Text = $"{song.Artist} - {song.DisplayName}";

            // Load album art
            if (!string.IsNullOrEmpty(song.AlbumImageUrl))
            {
                try
                {
                    var bitmap = new BitmapImage();
                    bitmap.BeginInit();
                    bitmap.UriSource = new Uri(song.AlbumImageUrl);
                    bitmap.CacheOption = BitmapCacheOption.OnLoad;
                    bitmap.EndInit();
                    CurrentAlbumArt.ImageSource = bitmap;
                }
                catch { }
            }

            try
            {
                // Stop current playback
                if (outputDevice != null)
                {
                    outputDevice.PlaybackStopped -= OutputDevice_PlaybackStopped;
                    outputDevice.Stop();
                    outputDevice.Dispose();
                    outputDevice = null;
                }
                
                if (reader != null)
                {
                    reader.Dispose();
                    reader = null;
                }

                // Try to resolve local path first
                string? resolvedPath = ResolveSongPath(song.Path, song.Name);
                
                if (!string.IsNullOrEmpty(resolvedPath) && File.Exists(resolvedPath))
                {
                    reader = new AudioFileReader(resolvedPath);
                }
                else
                {
                    // Try remote sources
                    string[] remoteBases = new[] 
                    { 
                        $"{apiUrl}/play/", 
                        $"{apiUrl}/play-unreleased/", 
                        $"{apiUrl}/play-artists/" 
                    };
                    
                    bool found = false;
                    foreach (string baseUrl in remoteBases)
                    {
                        try
                        {
                            string url = $"{baseUrl}{Uri.EscapeDataString(song.Name)}";
                            reader = new MediaFoundationReader(url);
                            found = true;
                            break;
                        }
                        catch
                        {
                            reader?.Dispose();
                            reader = null;
                        }
                    }
                    
                    if (!found)
                    {
                        MessageBox.Show($"Song '{song.Name}' not found.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                }

                totalDuration = reader.TotalTime;
                
                // Setup equalizer
                var sampleProvider = reader.ToSampleProvider();
                equalizer = new Equalizer(sampleProvider, bands);
                ApplyEqualizerFromSliders();
                
                // Setup output device
                outputDevice = new WaveOutEvent();
                outputDevice.Init(equalizer);
                outputDevice.Volume = (float)(VolumeSlider.Value / 100.0);
                outputDevice.PlaybackStopped += OutputDevice_PlaybackStopped;
                outputDevice.Play();
                
                timer.Start();
                
                // Update Discord Rich Presence
                if (outputDevice != null)
                {
                    UpdateDiscordPresence(song, isPaused: false);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error playing song: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private string? ResolveSongPath(string filePath, string songName)
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string[] localBases = new[]
            {
                Path.Combine(baseDir, "play"),
                Path.Combine(baseDir, "play-unreleased"),
                Path.Combine(baseDir, "play-artists")
            };

            foreach (string dir in localBases)
            {
                if (!string.IsNullOrWhiteSpace(songName))
                {
                    string candidate = Path.Combine(dir, Path.GetFileName(songName));
                    if (File.Exists(candidate)) return Path.GetFullPath(candidate);
                }
            }

            return null;
        }

        private void OutputDevice_PlaybackStopped(object? sender, StoppedEventArgs e)
        {
            Dispatcher.Invoke(() =>
            {
                if (e.Exception != null)
                {
                    MessageBox.Show($"Playback error: {e.Exception.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    ClearDiscordPresence();
                    return;
                }

                // Auto-play next song
                if (currentSongIndex + 1 < Songs.Count)
                {
                    PlaySong(currentSongIndex + 1);
                }
                else
                {
                    PlayPauseButton.Content = "▶";
                    timer.Stop();
                    ClearDiscordPresence();
                }
            });
        }

        private void ApplyEqualizerFromSliders()
        {
            if (equalizer == null) return;
            
            bands[0].Gain = (float)Eq1Slider.Value;
            bands[1].Gain = (float)Eq2Slider.Value;
            bands[2].Gain = (float)Eq3Slider.Value;
            bands[3].Gain = (float)Eq4Slider.Value;
            
            equalizer.Update();
        }

        // Event Handlers
        private void TitleBar_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ChangedButton == MouseButton.Left)
                DragMove();
        }

        private void MinimizeButton_Click(object sender, RoutedEventArgs e)
        {
            WindowState = WindowState.Minimized;
        }

        private void MaximizeButton_Click(object sender, RoutedEventArgs e)
        {
            if (WindowState == WindowState.Maximized)
            {
                WindowState = WindowState.Normal;
                // Restore rounded corners
                MaxHeight = double.PositiveInfinity;
            }
            else
            {
                WindowState = WindowState.Maximized;
                // Remove padding when maximized to avoid gaps
                MaxHeight = SystemParameters.MaximizedPrimaryScreenHeight;
            }
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            SaveEqualizerSettings();
            Application.Current.Shutdown();
        }

        private void PlayPauseButton_Click(object sender, RoutedEventArgs e)
        {
            if (outputDevice == null)
            {
                if (Songs.Count > 0)
                    PlaySong(0);
                return;
            }

            if (outputDevice.PlaybackState == PlaybackState.Playing)
            {
                outputDevice.Pause();
                PlayPauseButton.Content = "▶";
                
                // Update Discord presence to paused
                if (currentSongIndex >= 0 && currentSongIndex < Songs.Count)
                {
                    UpdateDiscordPresence(Songs[currentSongIndex], isPaused: true);
                }
            }
            else
            {
                outputDevice.Play();
                PlayPauseButton.Content = "II";
                
                // Update Discord presence to playing
                if (currentSongIndex >= 0 && currentSongIndex < Songs.Count)
                {
                    UpdateDiscordPresence(Songs[currentSongIndex], isPaused: false);
                }
            }
        }

        private void NextButton_Click(object sender, RoutedEventArgs e)
        {
            if (currentSongIndex + 1 < Songs.Count)
                PlaySong(currentSongIndex + 1);
        }

        private void PreviousButton_Click(object sender, RoutedEventArgs e)
        {
            if (currentSongIndex > 0)
                PlaySong(currentSongIndex - 1);
        }

        private void SongsDataGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (SongsDataGrid.SelectedItem is SongViewModel song)
            {
                int index = Songs.IndexOf(song);
                if (index >= 0)
                    PlaySong(index);
            }
        }
        
        private void PlaySongButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is SongViewModel song)
            {
                int index = Songs.IndexOf(song);
                if (index >= 0)
                    PlaySong(index);
            }
        }

        private void VolumeSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (outputDevice != null)
                outputDevice.Volume = (float)(VolumeSlider.Value / 100.0);
        }

        private void ProgressSlider_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            isUserDragging = true;
        }

        private void ProgressSlider_PreviewMouseUp(object sender, MouseButtonEventArgs e)
        {
            isUserDragging = false;
            
            if (reader != null)
            {
                double newSeconds = (ProgressSlider.Value / 100.0) * totalDuration.TotalSeconds;
                reader.CurrentTime = TimeSpan.FromSeconds(newSeconds);
            }
        }

        private void EqualizerChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            ApplyEqualizerFromSliders();
        }

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            // Refresh the CollectionView filter
            songsView?.Refresh();
        }
        
        private void SongsDataGrid_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            // Find which row was clicked
            var row = FindVisualParent<DataGridRow>(e.OriginalSource as DependencyObject);
            if (row != null && row.Item is SongViewModel song)
            {
                // Check if it's a button click (play or like button)
                var button = FindVisualParent<Button>(e.OriginalSource as DependencyObject);
                if (button != null)
                {
                    // Let the button handle its own click event
                    return;
                }
                
                // Play the song on any other click
                int index = Songs.IndexOf(song);
                if (index >= 0)
                {
                    PlaySong(index);
                    e.Handled = true;
                }
            }
        }
        
        private T? FindVisualParent<T>(DependencyObject? child) where T : DependencyObject
        {
            while (child != null)
            {
                child = VisualTreeHelper.GetParent(child);
                if (child is T parent)
                    return parent;
            }
            return null;
        }
        
        private void ToggleSettingsMenu_Click(object sender, RoutedEventArgs e)
        {
            if (SettingsPanel.Visibility == Visibility.Visible)
            {
                // Slide out animation
                var animation = new DoubleAnimation
                {
                    From = 0,
                    To = 300,
                    Duration = TimeSpan.FromMilliseconds(300),
                    EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
                };
                
                var translateTransform = new TranslateTransform();
                SettingsPanel.RenderTransform = translateTransform;
                
                animation.Completed += (s, ev) => SettingsPanel.Visibility = Visibility.Collapsed;
                translateTransform.BeginAnimation(TranslateTransform.XProperty, animation);
            }
            else
            {
                // Slide in animation
                SettingsPanel.Visibility = Visibility.Visible;
                
                var animation = new DoubleAnimation
                {
                    From = 300,
                    To = 0,
                    Duration = TimeSpan.FromMilliseconds(300),
                    EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
                };
                
                var translateTransform = new TranslateTransform();
                SettingsPanel.RenderTransform = translateTransform;
                translateTransform.BeginAnimation(TranslateTransform.XProperty, animation);
            }
        }
        
        // Theme switching
        private void ApplyDarkTheme_Click(object sender, RoutedEventArgs e)
        {
            ApplyTheme(isDark: true);
            SaveEqualizerSettings();
        }
        
        private void ApplyLightTheme_Click(object sender, RoutedEventArgs e)
        {
            ApplyTheme(isDark: false);
            SaveEqualizerSettings();
        }
        
        private void ApplyTheme(bool isDark)
        {
            var resources = Application.Current.Resources;
            if (isDark)
            {
                resources["AppBackgroundBrush"] = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#000000"));
                resources["TitleBarBrush"] = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#CC000000"));
                resources["SurfaceBrush"] = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#CC000000"));
                resources["TextPrimaryBrush"] = new SolidColorBrush(Colors.White);
                resources["TextSecondaryBrush"] = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#B3B3B3"));
            }
            else
            {
                resources["AppBackgroundBrush"] = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFFFFF"));
                resources["TitleBarBrush"] = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#F2F2F2"));
                resources["SurfaceBrush"] = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFFFFFFF"));
                resources["TextPrimaryBrush"] = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#111111"));
                resources["TextSecondaryBrush"] = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#444444"));
            }
        }
        
        // Equalizer Presets
        private void ApplyFlatPreset_Click(object sender, RoutedEventArgs e)
        {
            Eq1Slider.Value = 0;
            Eq2Slider.Value = 0;
            Eq3Slider.Value = 0;
            Eq4Slider.Value = 0;
        }
        
        private void ApplyBassBoostPreset_Click(object sender, RoutedEventArgs e)
        {
            Eq1Slider.Value = 12;
            Eq2Slider.Value = 8;
            Eq3Slider.Value = 0;
            Eq4Slider.Value = -2;
        }
        
        private void ApplyVocalPreset_Click(object sender, RoutedEventArgs e)
        {
            Eq1Slider.Value = -2;
            Eq2Slider.Value = 4;
            Eq3Slider.Value = 8;
            Eq4Slider.Value = 6;
        }
        
        private void ApplyRockPreset_Click(object sender, RoutedEventArgs e)
        {
            Eq1Slider.Value = 8;
            Eq2Slider.Value = 5;
            Eq3Slider.Value = -3;
            Eq4Slider.Value = 7;
        }
        
        private void ApplyPopPreset_Click(object sender, RoutedEventArgs e)
        {
            Eq1Slider.Value = -1;
            Eq2Slider.Value = 3;
            Eq3Slider.Value = 5;
            Eq4Slider.Value = 4;
        }
        
        private void ApplyJazzPreset_Click(object sender, RoutedEventArgs e)
        {
            Eq1Slider.Value = 4;
            Eq2Slider.Value = 2;
            Eq3Slider.Value = 6;
            Eq4Slider.Value = 5;
        }
        
        private void ApplyElectronicPreset_Click(object sender, RoutedEventArgs e)
        {
            Eq1Slider.Value = 10;
            Eq2Slider.Value = 3;
            Eq3Slider.Value = 0;
            Eq4Slider.Value = 8;
        }
        
        private void ApplyHipHopPreset_Click(object sender, RoutedEventArgs e)
        {
            Eq1Slider.Value = 12;
            Eq2Slider.Value = 6;
            Eq3Slider.Value = 2;
            Eq4Slider.Value = -1;
        }
        
        private void ApplyClassicalPreset_Click(object sender, RoutedEventArgs e)
        {
            Eq1Slider.Value = 0;
            Eq2Slider.Value = 0;
            Eq3Slider.Value = 3;
            Eq4Slider.Value = 6;
        }
        
        private void ApplyTrebleBoostPreset_Click(object sender, RoutedEventArgs e)
        {
            Eq1Slider.Value = -2;
            Eq2Slider.Value = 0;
            Eq3Slider.Value = 8;
            Eq4Slider.Value = 12;
        }
        
        private void ApplyCrystalClearPreset_Click(object sender, RoutedEventArgs e)
        {
            Eq1Slider.Value = 2;
            Eq2Slider.Value = 3;
            Eq3Slider.Value = 5;
            Eq4Slider.Value = 8;
        }
        
        private void ApplySoftPreset_Click(object sender, RoutedEventArgs e)
        {
            Eq1Slider.Value = 3;
            Eq2Slider.Value = 4;
            Eq3Slider.Value = 2;
            Eq4Slider.Value = -1;
        }
        
        // Spotify-style Progress Bar
        private void ProgressBar_MouseEnter(object sender, MouseEventArgs e)
        {
            ProgressThumb.Visibility = Visibility.Visible;
            if (ProgressTrack != null)
            {
                ProgressTrack.Height = 6;
            }
        }
        
        private void ProgressBar_MouseLeave(object sender, MouseEventArgs e)
        {
            if (!isUserDragging)
            {
                ProgressThumb.Visibility = Visibility.Collapsed;
                if (ProgressTrack != null)
                {
                    ProgressTrack.Height = 4;
                }
            }
        }
        
        private void ProgressSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (ProgressTrack != null && !double.IsNaN(ProgressSlider.ActualWidth))
            {
                double progressWidth = (ProgressSlider.Value / 100.0) * ProgressSlider.ActualWidth;
                ProgressTrack.Width = progressWidth;
                
                if (ProgressThumb != null)
                {
                    // Move the thumb using a RenderTransform since it's inside a Grid
                    var currentTransform = ProgressThumb.RenderTransform as TranslateTransform;
                    if (currentTransform == null)
                    {
                        currentTransform = new TranslateTransform();
                        ProgressThumb.RenderTransform = currentTransform;
                    }
                    currentTransform.X = progressWidth - (ProgressThumb.Width / 2.0);
                }
            }
        }
        
        // Library Panel
        private void ToggleLibraryPanel_Click(object sender, RoutedEventArgs e)
        {
            if (LibraryPanel.Visibility == Visibility.Visible)
            {
                // Slide out animation (to left)
                var animation = new DoubleAnimation
                {
                    From = 0,
                    To = -250,
                    Duration = TimeSpan.FromMilliseconds(300),
                    EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
                };
                
                var translateTransform = new TranslateTransform();
                LibraryPanel.RenderTransform = translateTransform;
                
                animation.Completed += (s, ev) => LibraryPanel.Visibility = Visibility.Collapsed;
                translateTransform.BeginAnimation(TranslateTransform.XProperty, animation);
            }
            else
            {
                // Slide in animation (from left)
                LibraryPanel.Visibility = Visibility.Visible;
                
                var animation = new DoubleAnimation
                {
                    From = -250,
                    To = 0,
                    Duration = TimeSpan.FromMilliseconds(300),
                    EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
                };
                
                var translateTransform = new TranslateTransform();
                LibraryPanel.RenderTransform = translateTransform;
                translateTransform.BeginAnimation(TranslateTransform.XProperty, animation);
            }
        }
        
        // Queue Panel
        private void ToggleQueuePanel_Click(object sender, RoutedEventArgs e)
        {
            if (QueuePanel.Visibility == Visibility.Visible)
            {
                // Slide out animation
                var animation = new DoubleAnimation
                {
                    From = 0,
                    To = 350,
                    Duration = TimeSpan.FromMilliseconds(300),
                    EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
                };
                
                var translateTransform = new TranslateTransform();
                QueuePanel.RenderTransform = translateTransform;
                
                animation.Completed += (s, ev) => QueuePanel.Visibility = Visibility.Collapsed;
                translateTransform.BeginAnimation(TranslateTransform.XProperty, animation);
            }
            else
            {
                // Slide in animation
                QueuePanel.Visibility = Visibility.Visible;
                
                var animation = new DoubleAnimation
                {
                    From = 350,
                    To = 0,
                    Duration = TimeSpan.FromMilliseconds(300),
                    EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
                };
                
                var translateTransform = new TranslateTransform();
                QueuePanel.RenderTransform = translateTransform;
                translateTransform.BeginAnimation(TranslateTransform.XProperty, animation);
            }
        }
        
        private void QueueSearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            likedSongsView?.Refresh();
        }
        
        private bool FilterLikedSongs(object obj)
        {
            if (string.IsNullOrWhiteSpace(QueueSearchBox.Text))
                return true;
                
            var song = obj as SongViewModel;
            if (song == null) return false;
            
            string searchText = QueueSearchBox.Text.ToLower();
            return song.DisplayName.ToLower().Contains(searchText) ||
                   song.Artist.ToLower().Contains(searchText);
        }
        
        private void QueueItem_MouseEnter(object sender, MouseEventArgs e)
        {
            if (sender is Border border)
                border.Background = new SolidColorBrush(Color.FromRgb(20, 20, 20));
        }
        
        private void QueueItem_MouseLeave(object sender, MouseEventArgs e)
        {
            if (sender is Border border)
                border.Background = Brushes.Transparent;
        }
        
        private void QueueItem_Click(object sender, MouseButtonEventArgs e)
        {
            if (sender is Border border && border.DataContext is SongViewModel song)
            {
                // Find in main list and play
                var mainSong = Songs.FirstOrDefault(s => s.Path == song.Path);
                if (mainSong != null)
                {
                    int index = Songs.IndexOf(mainSong);
                    if (index >= 0)
                    {
                        // Auto-hide Queue panel
                        if (QueuePanel.Visibility == Visibility.Visible)
                        {
                            ToggleQueuePanel_Click(sender, new RoutedEventArgs());
                        }
                        
                        PlaySong(index);
                    }
                }
            }
        }
        
        // Add to Playlist functionality
        private void ToggleLike_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is SongViewModel song)
            {
                // Store the current song and open the slide panel
                currentSongForPlaylist = song;
                OpenAddToPlaylistPanel(song);
            }
        }
        
        private void OpenAddToPlaylistPanel(SongViewModel song)
        {
            // Update song info
            AddToPlaylistSongTitle.Text = song.DisplayName;
            AddToPlaylistSongArtist.Text = song.Artist;
            
            // Load playlists with song status
            var playlistInfos = new System.Collections.ObjectModel.ObservableCollection<PlaylistItemInfo>();
            
            foreach (var playlist in playlistManager.Playlists)
            {
                var info = new PlaylistItemInfo
                {
                    Playlist = playlist,
                    Name = playlist.Name,
                    SongCountText = playlist.Songs.Count == 1 ? "1 song" : $"{playlist.Songs.Count} songs",
                    ContainsSong = playlist.Songs.Any(s => s.Path == song.Path)
                };
                playlistInfos.Add(info);
            }
            
            AddToPlaylistList.ItemsSource = playlistInfos;
            
            // Show/hide no playlists message
            NoPlaylistsInPanelMessage.Visibility = playlistInfos.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
            
            // Open the panel with slide animation
            if (AddToPlaylistPanel.Visibility != Visibility.Visible)
            {
                AddToPlaylistPanel.Visibility = Visibility.Visible;
                
                var animation = new DoubleAnimation
                {
                    From = 320,
                    To = 0,
                    Duration = TimeSpan.FromMilliseconds(300),
                    EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
                };
                
                var translateTransform = new TranslateTransform();
                AddToPlaylistPanel.RenderTransform = translateTransform;
                translateTransform.BeginAnimation(TranslateTransform.XProperty, animation);
            }
        }
        
        private void ToggleAddToPlaylistPanel_Click(object sender, RoutedEventArgs e)
        {
            if (AddToPlaylistPanel.Visibility == Visibility.Visible)
            {
                // Slide out animation
                var animation = new DoubleAnimation
                {
                    From = 0,
                    To = 320,
                    Duration = TimeSpan.FromMilliseconds(300),
                    EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
                };
                
                var translateTransform = new TranslateTransform();
                AddToPlaylistPanel.RenderTransform = translateTransform;
                
                animation.Completed += (s, ev) => AddToPlaylistPanel.Visibility = Visibility.Collapsed;
                translateTransform.BeginAnimation(TranslateTransform.XProperty, animation);
            }
        }
        
        private void CreateNewPlaylistFromPanel_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new CreatePlaylistDialog();
            if (dialog.ShowDialog() == true && currentSongForPlaylist != null)
            {
                var playlist = playlistManager.CreatePlaylist(dialog.PlaylistName, dialog.PlaylistDescription);
                playlistManager.AddSongToPlaylist(playlist, currentSongForPlaylist);
                
                // Close the Add to Playlist panel
                ToggleAddToPlaylistPanel_Click(sender, e);
                
                MessageBox.Show($"Playlist '{playlist.Name}' created and song added!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
        
        private void ToggleSongInPlaylist_Click(object sender, RoutedEventArgs e)
        {
            if (sender is not Button button || button.Tag is not PlaylistItemInfo playlistInfo || currentSongForPlaylist == null)
            {
                return;
            }
            
            var playlist = playlistInfo.Playlist;
            
            if (playlistInfo.ContainsSong)
            {
                // Remove from playlist
                playlistManager.RemoveSongFromPlaylist(playlist, currentSongForPlaylist.Path);
                
                // Close panel for smooth UX
                ToggleAddToPlaylistPanel_Click(sender, e);
                
                MessageBox.Show($"Removed from '{playlist.Name}'!", "Removed", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                // Add to playlist
                playlistManager.AddSongToPlaylist(playlist, currentSongForPlaylist);
                
                // Close panel for smooth UX
                ToggleAddToPlaylistPanel_Click(sender, e);
                
                MessageBox.Show($"Added to '{playlist.Name}'!", "Added", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
        
        private void LoadLikedSongsFromFile()
        {
            try
            {
                if (File.Exists(LikedSongsFile))
                {
                    string json = File.ReadAllText(LikedSongsFile);
                    var paths = JsonConvert.DeserializeObject<List<string>>(json);
                    if (paths != null)
                    {
                        likedSongPaths = new HashSet<string>(paths);
                    }
                }
            }
            catch { }
        }
        
        private void SaveLikedSongs()
        {
            try
            {
                string json = JsonConvert.SerializeObject(likedSongPaths.ToList(), Formatting.Indented);
                File.WriteAllText(LikedSongsFile, json);
            }
            catch { }
        }

        // Playlist Loading
        private async void LoadLikedSongs_Click(object sender, RoutedEventArgs e)
        {
            currentPlaylist = null;
            AddSongsToPlaylistButton.Visibility = Visibility.Collapsed;
            ManagePlaylistButton.Visibility = Visibility.Collapsed;
            
            // Auto-hide Library panel
            if (LibraryPanel.Visibility == Visibility.Visible)
            {
                ToggleLibraryPanel_Click(sender, e);
            }
            
            await LoadSongs("songs", "Liked Songs");
        }

        private async void LoadUnreleasedSongs_Click(object sender, RoutedEventArgs e)
        {
            // Auto-hide Library panel
            if (LibraryPanel.Visibility == Visibility.Visible)
            {
                ToggleLibraryPanel_Click(sender, e);
            }
            
            await LoadSongs("unreleased-songs", "Unreleased Songs");
        }

        private async void LoadSexySongs_Click(object sender, RoutedEventArgs e)
        {
            // Auto-hide Library panel
            if (LibraryPanel.Visibility == Visibility.Visible)
            {
                ToggleLibraryPanel_Click(sender, e);
            }
            
            await LoadSongs("sexy-songs", "Sexy Songs");
        }

        private async void LoadNightVibes_Click(object sender, RoutedEventArgs e)
        {
            // Auto-hide Library panel
            if (LibraryPanel.Visibility == Visibility.Visible)
            {
                ToggleLibraryPanel_Click(sender, e);
            }
            
            await LoadSongs("nightvibes", "Night Vibes");
        }

        private async void LoadSoundBoard_Click(object sender, RoutedEventArgs e)
        {
            // Auto-hide Library panel
            if (LibraryPanel.Visibility == Visibility.Visible)
            {
                ToggleLibraryPanel_Click(sender, e);
            }
            
            await LoadSongs("soundboard", "Sound Board");
        }

        private async void LoadArtistPlaylists_Click(object sender, RoutedEventArgs e)
        {
            // Auto-hide Library panel
            if (LibraryPanel.Visibility == Visibility.Visible)
            {
                ToggleLibraryPanel_Click(sender, e);
            }
            
            PlaylistTitle.Text = "Artist Playlists";
            await LoadSongs("artists", "Artist Playlists");
        }
        
        // Custom Playlist Management Methods
        private void OpenCreatePlaylistPanel_Click(object sender, RoutedEventArgs e)
        {
            // Clear the form
            CreatePlaylistNameBox.Text = "";
            CreatePlaylistDescriptionBox.Text = "";
            
            // Open the panel with slide animation
            if (CreatePlaylistPanel.Visibility != Visibility.Visible)
            {
                CreatePlaylistPanel.Visibility = Visibility.Visible;
                
                var animation = new DoubleAnimation
                {
                    From = -350,
                    To = 0,
                    Duration = TimeSpan.FromMilliseconds(300),
                    EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
                };
                
                var translateTransform = new TranslateTransform();
                CreatePlaylistPanel.RenderTransform = translateTransform;
                translateTransform.BeginAnimation(TranslateTransform.XProperty, animation);
                
                // Focus on name box
                CreatePlaylistNameBox.Focus();
            }
        }
        
        private void ToggleCreatePlaylistPanel_Click(object sender, RoutedEventArgs e)
        {
            if (CreatePlaylistPanel.Visibility == Visibility.Visible)
            {
                // Slide out animation
                var animation = new DoubleAnimation
                {
                    From = 0,
                    To = -350,
                    Duration = TimeSpan.FromMilliseconds(300),
                    EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
                };
                
                var translateTransform = new TranslateTransform();
                CreatePlaylistPanel.RenderTransform = translateTransform;
                
                animation.Completed += (s, ev) => CreatePlaylistPanel.Visibility = Visibility.Collapsed;
                translateTransform.BeginAnimation(TranslateTransform.XProperty, animation);
            }
        }
        
        private void CreatePlaylistFromPanel_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(CreatePlaylistNameBox.Text))
            {
                MessageBox.Show("Please enter a playlist name.", "Name Required", MessageBoxButton.OK, MessageBoxImage.Warning);
                CreatePlaylistNameBox.Focus();
                return;
            }
            
            string name = CreatePlaylistNameBox.Text.Trim();
            string description = CreatePlaylistDescriptionBox.Text.Trim();
            
            var playlist = playlistManager.CreatePlaylist(name, description);
            
            // Close the panel FIRST for smooth transition
            ToggleCreatePlaylistPanel_Click(sender, e);
            
            // Clear the form for next time
            CreatePlaylistNameBox.Text = "";
            CreatePlaylistDescriptionBox.Text = "";
            
            // Show success message after panel closes
            MessageBox.Show($"Playlist '{playlist.Name}' created successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        
        private void LoadCustomPlaylist_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is Playlist playlist)
            {
                // Auto-hide Library panel
                if (LibraryPanel.Visibility == Visibility.Visible)
                {
                    ToggleLibraryPanel_Click(sender, e);
                }
                
                LoadCustomPlaylist(playlist);
            }
        }
        
        private void LoadCustomPlaylist(Playlist playlist)
        {
            currentPlaylist = playlist;
            PlaylistTitle.Text = playlist.Name;
            Songs.Clear();
            
            int index = 1;
            foreach (var song in playlist.Songs)
            {
                var songViewModel = new SongViewModel
                {
                    Index = index++,
                    Name = song.Name,
                    DisplayName = song.DisplayName,
                    Path = song.Path,
                    Artist = song.Artist,
                    AlbumImageUrl = song.AlbumImageUrl,
                    Duration = "0:00",
                    IsLiked = likedSongPaths.Contains(song.Path)
                };
                
                Songs.Add(songViewModel);
            }
            
            // Show playlist management buttons
            AddSongsToPlaylistButton.Visibility = Visibility.Visible;
            ManagePlaylistButton.Visibility = Visibility.Visible;
        }
        
        private void AddSongsToPlaylist_Click(object sender, RoutedEventArgs e)
        {
            if (currentPlaylist == null)
            {
                MessageBox.Show("Please select a playlist first.", "No Playlist Selected", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            
            var dialog = new AddSongsToPlaylistDialog(playlistManager, currentPlaylist);
            if (dialog.ShowDialog() == true)
            {
                // Reload the current playlist to show new songs
                LoadCustomPlaylist(currentPlaylist);
                MessageBox.Show($"Songs added to '{currentPlaylist.Name}'!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
        
        private void ManagePlaylist_Click(object sender, RoutedEventArgs e)
        {
            if (currentPlaylist == null)
            {
                MessageBox.Show("Please select a playlist first.", "No Playlist Selected", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            
            OpenManagePlaylistPanel(currentPlaylist);
        }
        
        private void OpenManagePlaylistPanel(Playlist playlist)
        {
            // Load playlist data into form
            ManagePlaylistNameBox.Text = playlist.Name;
            ManagePlaylistDescriptionBox.Text = playlist.Description;
            ManageSongCountText.Text = playlist.Songs.Count == 1 ? "1 song" : $"{playlist.Songs.Count} songs";
            ManageCreatedDateText.Text = $"Created: {playlist.CreatedDate:MMM dd, yyyy}";
            ManageModifiedDateText.Text = $"Last modified: {playlist.LastModifiedDate:MMM dd, yyyy}";
            
            // Load songs list
            var songs = new System.Collections.ObjectModel.ObservableCollection<PlaylistSong>(playlist.Songs);
            ManagePlaylistSongsList.ItemsSource = songs;
            
            // Open the panel with slide animation
            if (ManagePlaylistPanel.Visibility != Visibility.Visible)
            {
                ManagePlaylistPanel.Visibility = Visibility.Visible;
                
                var animation = new DoubleAnimation
                {
                    From = 400,
                    To = 0,
                    Duration = TimeSpan.FromMilliseconds(300),
                    EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
                };
                
                var translateTransform = new TranslateTransform();
                ManagePlaylistPanel.RenderTransform = translateTransform;
                translateTransform.BeginAnimation(TranslateTransform.XProperty, animation);
            }
        }
        
        private void ToggleManagePlaylistPanel_Click(object sender, RoutedEventArgs e)
        {
            if (ManagePlaylistPanel.Visibility == Visibility.Visible)
            {
                // Slide out animation
                var animation = new DoubleAnimation
                {
                    From = 0,
                    To = 400,
                    Duration = TimeSpan.FromMilliseconds(300),
                    EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
                };
                
                var translateTransform = new TranslateTransform();
                ManagePlaylistPanel.RenderTransform = translateTransform;
                
                animation.Completed += (s, ev) => ManagePlaylistPanel.Visibility = Visibility.Collapsed;
                translateTransform.BeginAnimation(TranslateTransform.XProperty, animation);
            }
        }
        
        private void RemoveSongFromPlaylistPanel_Click(object sender, RoutedEventArgs e)
        {
            if (currentPlaylist == null || sender is not Button button || button.Tag is not PlaylistSong song)
            {
                return;
            }
            
            var result = MessageBox.Show(
                $"Remove '{song.DisplayName}' from '{currentPlaylist.Name}'?",
                "Confirm Removal",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question
            );
            
            if (result == MessageBoxResult.Yes)
            {
                playlistManager.RemoveSongFromPlaylist(currentPlaylist, song.Path);
                
                // If current playlist is loaded in main view, refresh it
                if (PlaylistTitle.Text == currentPlaylist.Name)
                {
                    LoadCustomPlaylist(currentPlaylist);
                }
                
                // Refresh the panel to show updated list
                OpenManagePlaylistPanel(currentPlaylist);
            }
        }
        
        private void SavePlaylistChangesFromPanel_Click(object sender, RoutedEventArgs e)
        {
            if (currentPlaylist == null)
            {
                return;
            }
            
            if (string.IsNullOrWhiteSpace(ManagePlaylistNameBox.Text))
            {
                MessageBox.Show("Please enter a playlist name.", "Name Required", MessageBoxButton.OK, MessageBoxImage.Warning);
                ManagePlaylistNameBox.Focus();
                return;
            }
            
            string newName = ManagePlaylistNameBox.Text.Trim();
            string newDescription = ManagePlaylistDescriptionBox.Text.Trim();
            
            // Update playlist details
            if (newName != currentPlaylist.Name)
            {
                playlistManager.RenamePlaylist(currentPlaylist, newName);
            }
            
            if (newDescription != currentPlaylist.Description)
            {
                playlistManager.UpdatePlaylistDescription(currentPlaylist, newDescription);
            }
            
            // Close the panel FIRST for smooth transition
            ToggleManagePlaylistPanel_Click(sender, e);
            
            // Update main view if this playlist is currently loaded
            if (PlaylistTitle.Text == currentPlaylist.Name || Songs.Count > 0)
            {
                LoadCustomPlaylist(currentPlaylist);
            }
            
            MessageBox.Show("Playlist updated successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        
        private void DeletePlaylistFromPanel_Click(object sender, RoutedEventArgs e)
        {
            if (currentPlaylist == null)
            {
                return;
            }
            
            var result = MessageBox.Show(
                $"Are you sure you want to delete '{currentPlaylist.Name}'? This cannot be undone.",
                "Confirm Delete",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning
            );
            
            if (result == MessageBoxResult.Yes)
            {
                string playlistName = currentPlaylist.Name;
                playlistManager.DeletePlaylist(currentPlaylist);
                
                // Close the panel FIRST
                ToggleManagePlaylistPanel_Click(sender, e);
                
                // Clear main view and load liked songs
                PlaylistTitle.Text = "Liked Songs";
                Songs.Clear();
                currentPlaylist = null;
                AddSongsToPlaylistButton.Visibility = Visibility.Collapsed;
                ManagePlaylistButton.Visibility = Visibility.Collapsed;
                LoadLikedSongs();
                
                MessageBox.Show($"Playlist '{playlistName}' deleted successfully.", "Deleted", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
        
        private void RemoveSongFromPlaylist_Click(object sender, RoutedEventArgs e)
        {
            if (currentPlaylist == null || sender is not Button button || button.Tag is not SongViewModel song)
            {
                return;
            }
            
            var result = MessageBox.Show(
                $"Remove '{song.DisplayName}' from '{currentPlaylist.Name}'?",
                "Confirm Removal",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question
            );
            
            if (result == MessageBoxResult.Yes)
            {
                playlistManager.RemoveSongFromPlaylist(currentPlaylist, song.Path);
                LoadCustomPlaylist(currentPlaylist);
            }
        }

        // Settings Management
        private void SaveEqualizerSettings()
        {
            try
            {
                // Safely resolve current theme
                string resolvedTheme = "dark";
                try
                {
                    if (Application.Current?.Resources != null && Application.Current.Resources.Contains("AppBackgroundBrush"))
                    {
                        if (Application.Current.Resources["AppBackgroundBrush"] is SolidColorBrush bg && bg.Color != (Color)ColorConverter.ConvertFromString("#000000"))
                        {
                            resolvedTheme = "light";
                        }
                    }
                }
                catch { resolvedTheme = "dark"; }

                var settings = new EqualizerSettings
                {
                    Eq1 = Eq1Slider != null ? (float)Eq1Slider.Value : 0f,
                    Eq2 = Eq2Slider != null ? (float)Eq2Slider.Value : 0f,
                    Eq3 = Eq3Slider != null ? (float)Eq3Slider.Value : 0f,
                    Eq4 = Eq4Slider != null ? (float)Eq4Slider.Value : 0f,
                    Volume = VolumeSlider != null ? (float)VolumeSlider.Value : 100f,
                    BackgroundImagePath = currentBackgroundImagePath,
                    BackgroundOpacity = BackgroundOpacitySlider != null ? (float)BackgroundOpacitySlider.Value : 30f,
                    Theme = resolvedTheme
                };

                string json = JsonConvert.SerializeObject(settings, Formatting.Indented);
                File.WriteAllText("equalizer_settings.json", json);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error saving settings: {ex.Message}");
            }
        }

        private void LoadEqualizerSettings()
        {
            try
            {
                if (File.Exists("equalizer_settings.json"))
                {
                    string json = File.ReadAllText("equalizer_settings.json");
                    var settings = JsonConvert.DeserializeObject<EqualizerSettings>(json);

                    if (settings != null)
                    {
                        _isInitializingSettings = true;
                        Eq1Slider.Value = settings.Eq1;
                        Eq2Slider.Value = settings.Eq2;
                        Eq3Slider.Value = settings.Eq3;
                        Eq4Slider.Value = settings.Eq4;
                        VolumeSlider.Value = settings.Volume;
                        
                        // Load background image settings
                        BackgroundOpacitySlider.Value = settings.BackgroundOpacity;
                        // Apply background opacity immediately (won't trigger handler while initializing)
                        if (FullUIBackgroundBorder != null)
                        {
                            FullUIBackgroundBorder.Opacity = settings.BackgroundOpacity / 100.0;
                        }
                        if (OpacityValueText != null)
                        {
                            OpacityValueText.Text = $"{(int)settings.BackgroundOpacity}%";
                        }
                        if (!string.IsNullOrEmpty(settings.BackgroundImagePath) && File.Exists(settings.BackgroundImagePath))
                        {
                            ApplyBackgroundImage(settings.BackgroundImagePath);
                        }

                        // Apply theme
                        ApplyTheme(isDark: string.Equals(settings.Theme, "dark", StringComparison.OrdinalIgnoreCase));
                        _isInitializingSettings = false;
                        // Persist loaded settings to ensure consistency
                        SaveEqualizerSettings();
                    }
                }
            }
            catch { }
        }

        // Background Image Management
        private void SelectBackgroundImage_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var openFileDialog = new Microsoft.Win32.OpenFileDialog
                {
                    Title = "Select Background Image",
                    Filter = "Image Files (*.png;*.jpg;*.jpeg;*.bmp)|*.png;*.jpg;*.jpeg;*.bmp|All Files (*.*)|*.*",
                    InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyPictures)
                };

                if (openFileDialog.ShowDialog() == true)
                {
                    string imagePath = openFileDialog.FileName;
                    ApplyBackgroundImage(imagePath);
                    SaveEqualizerSettings();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading image: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ClearBackgroundImage_Click(object sender, RoutedEventArgs e)
        {
            FullUIBackgroundBrush.ImageSource = null;
            currentBackgroundImagePath = "";
            SaveEqualizerSettings();
        }

        private bool _isInitializingSettings = false;

        private void BackgroundOpacity_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (_isInitializingSettings) return;
            if (FullUIBackgroundBorder != null && OpacityValueText != null)
            {
                FullUIBackgroundBorder.Opacity = e.NewValue / 100.0;
                OpacityValueText.Text = $"{(int)e.NewValue}%";
                SaveEqualizerSettings();
            }
        }

        private void ApplyBackgroundImage(string imagePath)
        {
            try
            {
                var bitmap = new BitmapImage();
                bitmap.BeginInit();
                bitmap.UriSource = new Uri(imagePath, UriKind.Absolute);
                bitmap.CacheOption = BitmapCacheOption.OnLoad;
                bitmap.EndInit();
                
                FullUIBackgroundBrush.ImageSource = bitmap;
                currentBackgroundImagePath = imagePath;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error applying image: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void MainWindow_Closing(object? sender, System.ComponentModel.CancelEventArgs e)
        {
            // Save all settings when closing
            SaveEqualizerSettings();
        }

        protected override void OnClosed(EventArgs e)
        {
            base.OnClosed(e);
            
            // Save all settings before closing (backup)
            SaveEqualizerSettings();
            
            timer?.Stop();
            outputDevice?.Dispose();
            reader?.Dispose();
            _httpClient?.Dispose();
            
            // Dispose Discord client
            if (discordClient != null)
            {
                discordClient.ClearPresence();
                discordClient.Dispose();
            }
        }

        private void ResizeGrip_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ClickCount == 1 && WindowState == WindowState.Normal)
            {
                // Use Windows API to trigger native resize from bottom-right
                var helper = new System.Windows.Interop.WindowInteropHelper(this);
                var hwnd = helper.Handle;
                
                // Send WM_SYSCOMMAND (0x112) with SC_SIZE + WMSZ_BOTTOMRIGHT (0xF008)
                SendMessage(hwnd, 0x112, (IntPtr)0xF008, IntPtr.Zero);
            }
        }

        [System.Runtime.InteropServices.DllImport("user32.dll", CharSet = System.Runtime.InteropServices.CharSet.Auto)]
        private static extern IntPtr SendMessage(IntPtr hWnd, uint Msg, IntPtr wParam, IntPtr lParam);
    }

    // Models
    public class SongViewModel : INotifyPropertyChanged
    {
        public int Index { get; set; }
        public string Name { get; set; } = "";
        public string DisplayName { get; set; } = "";
        public string Path { get; set; } = "";
        public string Artist { get; set; } = "";
        public string? AlbumImageUrl { get; set; }
        public string Duration { get; set; } = "";
        
        private bool _isLiked;
        public bool IsLiked
        {
            get => _isLiked;
            set
            {
                _isLiked = value;
                OnPropertyChanged(nameof(IsLiked));
                OnPropertyChanged(nameof(LikeIcon));
            }
        }
        
        public string LikeIcon => IsLiked ? "❤" : "🤍";
        
        public event PropertyChangedEventHandler? PropertyChanged;
        
        protected void OnPropertyChanged(string name)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }

    public class Song
    {
        public string Name { get; set; } = "";
        public string Path { get; set; } = "";
        public string? Artist { get; set; }
        public string? Icon { get; set; }
        public string? albumImage { get; set; }
    }

    public class EqualizerSettings
    {
        public float Eq1 { get; set; }
        public float Eq2 { get; set; }
        public float Eq3 { get; set; }
        public float Eq4 { get; set; }
        public float Volume { get; set; } = 100;
        public string BackgroundImagePath { get; set; } = "";
        public float BackgroundOpacity { get; set; } = 30;
        public string Theme { get; set; } = "dark";
    }
    
    public class PlaylistItemInfo
    {
        public Playlist Playlist { get; set; } = null!;
        public string Name { get; set; } = "";
        public string SongCountText { get; set; } = "";
        public bool ContainsSong { get; set; }
    }
}
