using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using PacketDotNet;
using ZOPZSNIFF_WPF.Helpers;
using ZOPZSNIFF_WPF.ViewModels;
using ZOPZSNIFF_WPF.Views.Dialogs;
using ZOPZ_SNIFF.Config;

namespace ZOPZSNIFF_WPF.Views
{
    public partial class MainMenuView : UserControl
    {
        public MainMenuView()
        {
            InitializeComponent();
            DataContext = new MainMenuViewModel();
            Loaded += MainMenuView_Loaded;
            
        }

        private void MainMenuView_Loaded(object sender, RoutedEventArgs e)
        {
            // Unsubscribe to prevent multiple calls
            Loaded -= MainMenuView_Loaded;
            
            // Load tokens from configuration
            var userInfo = ZOPZ_SNIFF.Config.Configuration.UserInfoConfig;
            if (userInfo != null)
            {
                // Tool content is loaded dynamically when buttons are clicked

                // Load tokens into text boxes
                if (XboxTokenTextBox != null && !string.IsNullOrEmpty(userInfo.XboxToken))
                    XboxTokenTextBox.Text = userInfo.XboxToken;
                if (RecRoomTokenTextBox != null && !string.IsNullOrEmpty(userInfo.Recroomtoken))
                    RecRoomTokenTextBox.Text = userInfo.Recroomtoken;
                if (PlayStationTokenTextBox != null && !string.IsNullOrEmpty(userInfo.PSNToken))
                    PlayStationTokenTextBox.Text = userInfo.PSNToken;
            }

            // Load background image
            LoadBackgroundImage();
        }

        private void LoadBackgroundImage()
        {
            try
            {
                var settingsPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "settings", "background.txt");
                bool hasBackgroundImage = false;
                
                if (System.IO.File.Exists(settingsPath))
                {
                    var imagePath = System.IO.File.ReadAllText(settingsPath).Trim();
                    if (!string.IsNullOrWhiteSpace(imagePath) && System.IO.File.Exists(imagePath))
                    {
                        var bitmap = new System.Windows.Media.Imaging.BitmapImage();
                        bitmap.BeginInit();
                        bitmap.UriSource = new Uri(imagePath, UriKind.Absolute);
                        bitmap.CacheOption = System.Windows.Media.Imaging.BitmapCacheOption.OnLoad;
                        bitmap.EndInit();
                        bitmap.Freeze();

                        if (BackgroundImageBrush != null && MainGrid != null)
                        {
                            BackgroundImageBrush.ImageSource = bitmap;
                            // Restore ImageBrush as background when image is loaded
                            MainGrid.Background = BackgroundImageBrush;
                            hasBackgroundImage = true;
                        }
                    }
                }
                
                if (!hasBackgroundImage)
                {
                    // Clear background image if path is empty or file doesn't exist
                    if (BackgroundImageBrush != null)
                    {
                        BackgroundImageBrush.ImageSource = null;
                    }
                    // Set background to static dark color when no image
                    if (MainGrid != null)
                    {
                        MainGrid.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#0F0F0F"));
                    }
                }
                
                // Update UI element transparency based on background image
                UpdateUITransparency(hasBackgroundImage);
            }
            catch (Exception ex)
            {
                // Silently fail - background image is optional
                System.Diagnostics.Debug.WriteLine($"Failed to load background image: {ex.Message}");
                // Set background to static dark color on error
                if (MainGrid != null)
                {
                    MainGrid.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#0F0F0F"));
                }
                UpdateUITransparency(false);
            }
        }
        
        private void UpdateUITransparency(bool hasBackgroundImage)
        {
            try
            {
                if (hasBackgroundImage)
                {
                    // Make UI elements transparent to show background image
                    if (ContentGrid != null)
                    {
                        ContentGrid.Background = Brushes.Transparent;
                    }
                    if (ControlsBarBorder != null)
                    {
                        ControlsBarBorder.Background = Brushes.Transparent;
                        ControlsBarBorder.BorderBrush = Brushes.Transparent;
                    }
                    if (MainTabControl != null)
                    {
                        MainTabControl.Background = Brushes.Transparent;
                    }
                    
                    // Update all tab content grids and borders to be transparent
                    UpdateTabContentTransparency(true);
                }
                else
                {
                    // Make UI elements opaque with solid backgrounds
                    if (ContentGrid != null)
                    {
                        ContentGrid.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#0F0F0F"));
                    }
                    if (ControlsBarBorder != null)
                    {
                        ControlsBarBorder.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#0F0F0F"));
                        ControlsBarBorder.BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#2A2A2A"));
                    }
                    if (MainTabControl != null)
                    {
                        MainTabControl.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#0F0F0F"));
                    }
                    
                    // Update all tab content grids and borders to be opaque
                    UpdateTabContentTransparency(false);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error updating UI transparency: {ex.Message}");
            }
        }
        
        private void UpdateTabContentTransparency(bool isTransparent)
        {
            try
            {
                if (MainTabControl == null) return;
                
                // Iterate through all TabItems
                foreach (TabItem tabItem in MainTabControl.Items)
                {
                    DependencyObject tabContent = tabItem.Content as DependencyObject;
                    if (tabContent == null) continue;
                    
                    // Handle Grid content
                    if (tabContent is Grid tabGrid)
                    {
                        // Update Grid background
                        if (isTransparent)
                        {
                            tabGrid.Background = Brushes.Transparent;
                        }
                        else
                        {
                            tabGrid.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#0F0F0F"));
                        }
                    }
                    
                    // Find all Border elements within the tab content (recursively)
                    var borders = FindVisualChildren<Border>(tabContent);
                    foreach (Border border in borders)
                    {
                        // Only update borders that wrap DataGrids or have the dark theme background color
                        // Check if this border contains a DataGrid as a child
                        bool containsDataGrid = FindVisualChildren<DataGrid>(border).Any();
                        
                        // Check if border has the dark theme background color (#141414)
                        bool hasDarkBackground = border.Background is SolidColorBrush brush && 
                                                brush.Color.R == 0x14 && brush.Color.G == 0x14 && brush.Color.B == 0x14;
                        
                        if (containsDataGrid || hasDarkBackground)
                        {
                            if (isTransparent)
                            {
                                border.Background = Brushes.Transparent;
                                border.BorderBrush = Brushes.Transparent;
                            }
                            else
                            {
                                border.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#141414"));
                                border.BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#2A2A2A"));
                            }
                        }
                    }
                    
                    // Find all DataGrid elements within the tab content
                    var dataGrids = FindVisualChildren<DataGrid>(tabContent);
                    foreach (DataGrid dataGrid in dataGrids)
                    {
                        if (isTransparent)
                        {
                            dataGrid.Background = Brushes.Transparent;
                            dataGrid.RowBackground = Brushes.Transparent;
                            dataGrid.AlternatingRowBackground = Brushes.Transparent;
                        }
                        else
                        {
                            dataGrid.Background = Brushes.Transparent; // Keep transparent for row styling
                            dataGrid.RowBackground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#141414"));
                            dataGrid.AlternatingRowBackground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#141414"));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error updating tab content transparency: {ex.Message}");
            }
        }
        
        private static IEnumerable<T> FindVisualChildren<T>(DependencyObject depObj) where T : DependencyObject
        {
            if (depObj != null)
            {
                for (int i = 0; i < VisualTreeHelper.GetChildrenCount(depObj); i++)
                {
                    DependencyObject child = VisualTreeHelper.GetChild(depObj, i);
                    if (child != null && child is T)
                    {
                        yield return (T)child;
                    }

                    foreach (T childOfChild in FindVisualChildren<T>(child))
                    {
                        yield return childOfChild;
                    }
                }
            }
        }
        
        public void RefreshBackgroundImage()
        {
            LoadBackgroundImage();
        }

        private void XboxToolButton_Click(object sender, RoutedEventArgs e)
        {
            XboxTokenPanel.Visibility = Visibility.Visible;
            RecRoomTokenPanel.Visibility = Visibility.Collapsed;
            PlayStationTokenPanel.Visibility = Visibility.Collapsed;
            ToolContent.Content = null;
        }

        private void RecRoomToolButton_Click(object sender, RoutedEventArgs e)
        {
            XboxTokenPanel.Visibility = Visibility.Collapsed;
            RecRoomTokenPanel.Visibility = Visibility.Visible;
            PlayStationTokenPanel.Visibility = Visibility.Collapsed;
            ToolContent.Content = null;
        }

        private void PlayStationToolButton_Click(object sender, RoutedEventArgs e)
        {
            XboxTokenPanel.Visibility = Visibility.Collapsed;
            RecRoomTokenPanel.Visibility = Visibility.Collapsed;
            PlayStationTokenPanel.Visibility = Visibility.Visible;
            ToolContent.Content = null;
        }

        private async void XboxAuthorizeButton_Click(object sender, RoutedEventArgs e)
        {
            var userInfo = ZOPZ_SNIFF.Config.Configuration.UserInfoConfig;
            if (userInfo != null && !string.IsNullOrEmpty(XboxTokenTextBox.Text))
            {
                userInfo.XboxToken = XboxTokenTextBox.Text;
                ZOPZ_SNIFF.Config.Configuration.SaveConfiguration(userInfo);
                
                var window = new XboxPartyOptionsView(userInfo.XboxToken)
                {
                    Owner = Window.GetWindow(this)
                };
                window.ShowDialog();
            }
        }

        private void RecRoomAuthorizeButton_Click(object sender, RoutedEventArgs e)
        {
            var userInfo = ZOPZ_SNIFF.Config.Configuration.UserInfoConfig;
            if (userInfo != null)
            {
                if (string.IsNullOrEmpty(RecRoomTokenTextBox.Text) && !string.IsNullOrEmpty(userInfo.Recroomtoken))
                {
                    RecRoomTokenTextBox.Text = userInfo.Recroomtoken;
                }
                else if (!string.IsNullOrEmpty(RecRoomTokenTextBox.Text))
                {
                    userInfo.Recroomtoken = RecRoomTokenTextBox.Text;
                    ZOPZ_SNIFF.Config.Configuration.SaveConfiguration(userInfo);
                }
                
                var window = new RecView(userInfo.Recroomtoken)
                {
                    Owner = Window.GetWindow(this)
                };
                window.ShowDialog();
            }
        }

        private void PlayStationAuthorizeButton_Click(object sender, RoutedEventArgs e)
        {
            var userInfo = ZOPZ_SNIFF.Config.Configuration.UserInfoConfig;
            if (userInfo != null)
            {
                if (string.IsNullOrEmpty(PlayStationTokenTextBox.Text) && !string.IsNullOrEmpty(userInfo.PSNToken))
                {
                    PlayStationTokenTextBox.Text = userInfo.PSNToken;
                }
                else if (!string.IsNullOrEmpty(PlayStationTokenTextBox.Text))
                {
                    userInfo.PSNToken = PlayStationTokenTextBox.Text;
                    ZOPZ_SNIFF.Config.Configuration.SaveConfiguration(userInfo);
                }
                
                var window = new PlayStationToolView(userInfo.PSNToken)
                {
                    Owner = Window.GetWindow(this)
                };
                window.ShowDialog();
            }
        }

        private void CopyFilteredToClipboard(object sender, RoutedEventArgs e)
        {
            if (DataContext is MainMenuViewModel vm)
            {
                var selected = GetSelectedFilteredEntry(sender);
                if (selected != null)
                {
                    var textToCopy = $"{selected.IPAddress ?? string.Empty} {selected.Port}";
                    Clipboard.SetText(textToCopy);
                    NotificationHelper.ShowNotification("IP Address and Port copied to clipboard", NotificationType.Success);
                }
                else
                {
                    NotificationHelper.ShowNotification("Please select a row to copy.", NotificationType.Warning);
                }
            }
        }

        private void CopyFilteredRowToClipboard(object sender, RoutedEventArgs e)
        {
            if (DataContext is MainMenuViewModel vm)
            {
                var selected = GetSelectedFilteredEntry(sender);
                if (selected != null)
                {
                    var rowText = $"{selected.Label}\t{selected.Filters}\t{selected.IPAddress}\t{selected.Port}\t{selected.Country}\t{selected.State}\t{selected.City}\t{selected.ISP}\t{selected.Packets}";
                    Clipboard.SetText(rowText);
                    NotificationHelper.ShowNotification("Row copied to clipboard", NotificationType.Success);
                }
                else
                {
                    NotificationHelper.ShowNotification("Please select a row to copy.", NotificationType.Warning);
                }
            }
        }

        private void PingFiltered(object sender, RoutedEventArgs e)
        {
            if (DataContext is MainMenuViewModel vm)
            {
                var selected = GetSelectedFilteredEntry(sender);
                if (selected != null && !string.IsNullOrWhiteSpace(selected.IPAddress))
                {
                    Process.Start("CMD.exe", $"/K mode con lines=25 cols=60 & ping {selected.IPAddress} -t");
                }
            }
        }

        private void OpenPacketAnalyzerFiltered(object sender, RoutedEventArgs e)
        {
            if (DataContext is MainMenuViewModel vm)
            {
                var selected = GetSelectedFilteredEntry(sender);
                if (selected != null && !string.IsNullOrWhiteSpace(selected.IPAddress))
                {
                    var packets = vm.GetPacketsForIp(selected.IPAddress);
                    if (packets != null && packets.Count > 0)
                    {
                        var window = new Window
                        {
                            Title = "Packet Analyzer",
                            Width = 900,
                            Height = 600,
                            Owner = Window.GetWindow(this),
                            WindowStartupLocation = WindowStartupLocation.CenterOwner,
                            WindowStyle = WindowStyle.None,
                            ResizeMode = ResizeMode.CanResize,
                            AllowsTransparency = true,
                            Background = System.Windows.Media.Brushes.Transparent
                        };
                        // Wrap in border (PacketAnalyzerView has its own header)
                        var border = new Border
                        {
                            Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#1E1E1E")),
                            BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#3A3A3A")),
                            BorderThickness = new Thickness(1),
                            Child = new PacketAnalyzerView(packets)
                        };
                        window.Content = border;
                        window.ShowDialog();
                    }
                    else
                    {
                        NotificationHelper.ShowNotification("No packets found for this IP address.", NotificationType.Info);
                    }
                }
            }
        }

        private void CopyUnfilteredToClipboard(object sender, RoutedEventArgs e)
        {
            if (DataContext is MainMenuViewModel vm)
            {
                var selected = GetSelectedUnfilteredEntry(sender);
                if (selected != null)
                {
                    var textToCopy = $"{selected.IPAddress ?? string.Empty} {selected.Port}";
                    Clipboard.SetText(textToCopy);
                    NotificationHelper.ShowNotification("IP Address and Port copied to clipboard", NotificationType.Success);
                }
                else
                {
                    NotificationHelper.ShowNotification("Please select a row to copy.", NotificationType.Warning);
                }
            }
        }

        private void CopyUnfilteredRowToClipboard(object sender, RoutedEventArgs e)
        {
            if (DataContext is MainMenuViewModel vm)
            {
                var selected = GetSelectedUnfilteredEntry(sender);
                if (selected != null)
                {
                    var rowText = $"{selected.Label}\t{selected.IPAddress}\t{selected.Port}\t{selected.Country}\t{selected.State}\t{selected.City}\t{selected.ISP}\t{selected.Packets}";
                    Clipboard.SetText(rowText);
                    NotificationHelper.ShowNotification("Row copied to clipboard", NotificationType.Success);
                }
                else
                {
                    NotificationHelper.ShowNotification("Please select a row to copy.", NotificationType.Warning);
                }
            }
        }

        private void PingUnfiltered(object sender, RoutedEventArgs e)
        {
            if (DataContext is MainMenuViewModel vm)
            {
                var selected = GetSelectedUnfilteredEntry(sender);
                if (selected != null && !string.IsNullOrWhiteSpace(selected.IPAddress))
                {
                    Process.Start("CMD.exe", $"/K mode con lines=25 cols=60 & ping {selected.IPAddress} -t");
                }
            }
        }

        private void OpenPacketAnalyzerUnfiltered(object sender, RoutedEventArgs e)
        {
            if (DataContext is MainMenuViewModel vm)
            {
                var selected = GetSelectedUnfilteredEntry(sender);
                if (selected != null && !string.IsNullOrWhiteSpace(selected.IPAddress))
                {
                    var packets = vm.GetPacketsForIp(selected.IPAddress);
                    if (packets != null && packets.Count > 0)
                    {
                        var window = new Window
                        {
                            Title = "Packet Analyzer",
                            Width = 900,
                            Height = 600,
                            Owner = Window.GetWindow(this),
                            WindowStartupLocation = WindowStartupLocation.CenterOwner,
                            WindowStyle = WindowStyle.None,
                            ResizeMode = ResizeMode.CanResize,
                            AllowsTransparency = true,
                            Background = System.Windows.Media.Brushes.Transparent
                        };
                        // Wrap in border (PacketAnalyzerView has its own header)
                        var border = new Border
                        {
                            Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#1E1E1E")),
                            BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#3A3A3A")),
                            BorderThickness = new Thickness(1),
                            Child = new PacketAnalyzerView(packets)
                        };
                        window.Content = border;
                        window.ShowDialog();
                    }
                    else
                    {
                        NotificationHelper.ShowNotification("No packets found for this IP address.", NotificationType.Info);
                    }
                }
            }
        }

        private void ClearSelectedFilteredRow(object sender, RoutedEventArgs e)
        {
            if (DataContext is MainMenuViewModel vm)
            {
                var selected = GetSelectedFilteredEntry(sender);
                if (selected != null)
                {
                    vm.FilteredEntries.Remove(selected);
                    NotificationHelper.ShowNotification("Row removed", NotificationType.Success);
                }
                else
                {
                    NotificationHelper.ShowNotification("Please select a row to remove.", NotificationType.Warning);
                }
            }
        }

        private void ClearSelectedUnfilteredRow(object sender, RoutedEventArgs e)
        {
            if (DataContext is MainMenuViewModel vm)
            {
                var selected = GetSelectedUnfilteredEntry(sender);
                if (selected != null)
                {
                    vm.UnfilteredEntries.Remove(selected);
                    NotificationHelper.ShowNotification("Row removed", NotificationType.Success);
                }
                else
                {
                    NotificationHelper.ShowNotification("Please select a row to remove.", NotificationType.Warning);
                }
            }
        }

        private Models.FilteredEntryModel? GetSelectedFilteredEntry(object? sender = null)
        {
            DataGrid? dataGrid = null;
            
            // First try to get from context menu's placement target
            if (sender is MenuItem menuItem)
            {
                var contextMenu = menuItem.Parent as ContextMenu;
                if (contextMenu?.PlacementTarget is DataGrid dg)
                {
                    dataGrid = dg;
                    // Try to find and select the row under the context menu
                    if (contextMenu.PlacementTarget is FrameworkElement element)
                    {
                        var row = FindVisualParent<DataGridRow>(element);
                        if (row != null && row.Item is Models.FilteredEntryModel rowEntry)
                        {
                            dataGrid.SelectedItem = rowEntry;
                            return rowEntry;
                        }
                    }
                    // If row is already selected, return it
                    if (dataGrid.SelectedItem is Models.FilteredEntryModel selectedEntry)
                    {
                        return selectedEntry;
                    }
                }
            }
            
            // Fallback: Find the DataGrid in the Filtered Games tab
            if (dataGrid == null && MainTabControl != null)
            {
                // Find Filtered Games tab by header
                foreach (TabItem tabItem in MainTabControl.Items)
                {
                    if (tabItem.Header?.ToString() == "Filtered Games" && tabItem.Content is Grid grid)
                    {
                        dataGrid = grid.Children.OfType<DataGrid>().FirstOrDefault();
                        break;
                    }
                }
            }
            
            if (dataGrid?.SelectedItem is Models.FilteredEntryModel finalEntry)
            {
                return finalEntry;
            }
            
            return null;
        }
        
        private static T? FindVisualParent<T>(DependencyObject? child) where T : DependencyObject
        {
            while (child != null)
            {
                child = VisualTreeHelper.GetParent(child);
                if (child is T parent)
                    return parent;
            }
            return null;
        }

        private Models.UnfilteredEntryModel? GetSelectedUnfilteredEntry(object? sender = null)
        {
            DataGrid? dataGrid = null;
            
            // First try to get from context menu's placement target
            if (sender is MenuItem menuItem)
            {
                var contextMenu = menuItem.Parent as ContextMenu;
                if (contextMenu?.PlacementTarget is DataGrid dg)
                {
                    dataGrid = dg;
                    // Try to find and select the row under the context menu
                    if (contextMenu.PlacementTarget is FrameworkElement element)
                    {
                        var row = FindVisualParent<DataGridRow>(element);
                        if (row != null && row.Item is Models.UnfilteredEntryModel rowEntry)
                        {
                            dataGrid.SelectedItem = rowEntry;
                            return rowEntry;
                        }
                    }
                    // If row is already selected, return it
                    if (dataGrid.SelectedItem is Models.UnfilteredEntryModel selectedEntry)
                    {
                        return selectedEntry;
                    }
                }
            }
            
            // Fallback: Find the DataGrid in the Other Info tab
            if (dataGrid == null && MainTabControl != null)
            {
                // Find Other Info tab by header
                foreach (TabItem tabItem in MainTabControl.Items)
                {
                    if (tabItem.Header?.ToString() == "Other Info" && tabItem.Content is Grid grid)
                    {
                        dataGrid = grid.Children.OfType<DataGrid>().FirstOrDefault();
                        break;
                    }
                }
            }
            
            if (dataGrid?.SelectedItem is Models.UnfilteredEntryModel finalEntry)
            {
                return finalEntry;
            }
            
            return null;
        }

        private void TargetPsnTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                if (DataContext is MainMenuViewModel vm)
                {
                    var textBox = sender as TextBox;
                    if (textBox != null && !string.IsNullOrWhiteSpace(textBox.Text))
                    {
                        string input = textBox.Text.Trim();
                        if (string.IsNullOrEmpty(input))
                        {
                            Helpers.NotificationHelper.ShowNotification("Please enter a game name or username.");
                            return;
                        }

                        // Get selected PSN IP from PlayStation tab
                        string? selectedIp = null;
                        if (MainTabControl != null)
                        {
                            // Find PlayStation tab (index 3)
                            if (MainTabControl.Items.Count > 3)
                            {
                                var psnTab = MainTabControl.Items[3] as TabItem;
                                if (psnTab?.Content is Grid grid)
                                {
                                    var dataGrid = grid.Children.OfType<DataGrid>().FirstOrDefault();
                                    if (dataGrid?.SelectedItem is Models.PsnEntryModel entry)
                                    {
                                        selectedIp = entry.IPAddress;
                                    }
                                }
                            }
                        }

                        if (string.IsNullOrEmpty(selectedIp))
                        {
                            Helpers.NotificationHelper.ShowNotification("Please select a row in the PSN grid first.");
                            return;
                        }

                        var packets = vm.GetPacketsForIp(selectedIp);
                        if (packets == null || packets.Count == 0)
                        {
                            Helpers.NotificationHelper.ShowNotification("No packets available for the selected IP.");
                            return;
                        }

                        // Process PSN decryption
                        var packet = packets.LastOrDefault();
                        if (packet == null)
                        {
                            Helpers.NotificationHelper.ShowNotification("No valid packet found.");
                            return;
                        }

                        byte[] payload = vm.GetPacketPayload(packet);
                        if (payload.Length == 0)
                        {
                            Helpers.NotificationHelper.ShowNotification("No payload data to decrypt.");
                            return;
                        }

                        string targetPsn = input;
                        if (vm.IsGameKey(input))
                        {
                            try
                            {
                                targetPsn = vm.DecryptPayload(payload, input);
                            }
                            catch (Exception ex)
                            {
                                Helpers.NotificationHelper.ShowNotification($"Decryption failed: {ex.Message}");
                                return;
                            }
                        }

                        // Update the PSN entry
                        var psnEntry = vm.PsnEntries.FirstOrDefault(x => x.IPAddress == selectedIp);
                        if (psnEntry != null)
                        {
                            psnEntry.Label = targetPsn;
                            Helpers.NotificationHelper.ShowNotification($"Updated username for IP {selectedIp} to {targetPsn}");
                        }
                        else
                        {
                            Helpers.NotificationHelper.ShowNotification("No matching PSN entry found for the selected IP.");
                        }
                    }
                }
            }
        }

        private void DecryptGameName_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key == System.Windows.Input.Key.Enter && DataContext is MainMenuViewModel vm)
            {
                vm.DecryptPsnPacketsCommand.Execute(null);
                e.Handled = true;
            }
        }

        private void CopyPsnToClipboard(object sender, RoutedEventArgs e)
        {
            if (DataContext is MainMenuViewModel vm)
            {
                var selected = GetSelectedPsnEntry(sender);
                if (selected != null)
                {
                    var textToCopy = $"{selected.IPAddress ?? string.Empty} {selected.Port}";
                    Clipboard.SetText(textToCopy);
                    NotificationHelper.ShowNotification("IP Address and Port copied to clipboard", NotificationType.Success);
                }
                else
                {
                    NotificationHelper.ShowNotification("Please select a row to copy.", NotificationType.Warning);
                }
            }
        }

        private void CopyPsnRowToClipboard(object sender, RoutedEventArgs e)
        {
            if (DataContext is MainMenuViewModel vm)
            {
                var selected = GetSelectedPsnEntry(sender);
                if (selected != null)
                {
                    var rowText = $"{selected.Label}\t{selected.IPAddress}\t{selected.Port}\t{selected.Country}\t{selected.State}\t{selected.City}\t{selected.ISP}\t{selected.Packets}";
                    Clipboard.SetText(rowText);
                    NotificationHelper.ShowNotification("Row copied to clipboard", NotificationType.Success);
                }
                else
                {
                    NotificationHelper.ShowNotification("Please select a row to copy.", NotificationType.Warning);
                }
            }
        }

        private void ClearSelectedPsnRow(object sender, RoutedEventArgs e)
        {
            if (DataContext is MainMenuViewModel vm)
            {
                var selected = GetSelectedPsnEntry(sender);
                if (selected != null)
                {
                    vm.PsnEntries.Remove(selected);
                    NotificationHelper.ShowNotification("Row removed", NotificationType.Success);
                }
                else
                {
                    NotificationHelper.ShowNotification("Please select a row to remove.", NotificationType.Warning);
                }
            }
        }

        private void PingPsn(object sender, RoutedEventArgs e)
        {
            if (DataContext is MainMenuViewModel vm)
            {
                var selected = GetSelectedPsnEntry(sender);
                if (selected != null && !string.IsNullOrWhiteSpace(selected.IPAddress))
                {
                    Process.Start("CMD.exe", $"/K mode con lines=25 cols=60 & ping {selected.IPAddress} -t");
                }
            }
        }

        private void OpenPacketAnalyzerPsn(object sender, RoutedEventArgs e)
        {
            if (DataContext is MainMenuViewModel vm)
            {
                var selected = GetSelectedPsnEntry(sender);
                if (selected != null && !string.IsNullOrWhiteSpace(selected.IPAddress))
                {
                    var packets = vm.GetPacketsForIp(selected.IPAddress);
                    if (packets != null && packets.Count > 0)
                    {
                        var window = new Window
                        {
                            Title = "Packet Analyzer",
                            Width = 900,
                            Height = 600,
                            Owner = Window.GetWindow(this),
                            WindowStartupLocation = WindowStartupLocation.CenterOwner,
                            WindowStyle = WindowStyle.None,
                            ResizeMode = ResizeMode.CanResize,
                            AllowsTransparency = true,
                            Background = System.Windows.Media.Brushes.Transparent
                        };
                        // Wrap in border (PacketAnalyzerView has its own header)
                        var border = new Border
                        {
                            Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#1E1E1E")),
                            BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#3A3A3A")),
                            BorderThickness = new Thickness(1),
                            Child = new PacketAnalyzerView(packets)
                        };
                        window.Content = border;
                        window.ShowDialog();
                    }
                    else
                    {
                        NotificationHelper.ShowNotification("No packets found for this IP address.", NotificationType.Info);
                    }
                }
            }
        }

        private Models.PsnEntryModel? GetSelectedPsnEntry(object? sender = null)
        {
            DataGrid? dataGrid = null;
            
            // First try to get from context menu's placement target
            if (sender is MenuItem menuItem)
            {
                var contextMenu = menuItem.Parent as ContextMenu;
                if (contextMenu?.PlacementTarget is DataGrid dg)
                {
                    dataGrid = dg;
                    // Try to find and select the row under the context menu
                    if (contextMenu.PlacementTarget is FrameworkElement element)
                    {
                        var row = FindVisualParent<DataGridRow>(element);
                        if (row != null && row.Item is Models.PsnEntryModel rowEntry)
                        {
                            dataGrid.SelectedItem = rowEntry;
                            return rowEntry;
                        }
                    }
                    // If row is already selected, return it
                    if (dataGrid.SelectedItem is Models.PsnEntryModel selectedEntry)
                    {
                        return selectedEntry;
                    }
                }
            }
            
            // Fallback: Find the DataGrid in the PlayStation tab
            if (dataGrid == null && MainTabControl != null)
            {
                // Find PlayStation tab by header
                foreach (TabItem tabItem in MainTabControl.Items)
                {
                    if (tabItem.Header?.ToString() == "PlayStation" && tabItem.Content is Grid grid)
                    {
                        dataGrid = grid.Children.OfType<DataGrid>().FirstOrDefault();
                        break;
                    }
                }
            }
            
            if (dataGrid?.SelectedItem is Models.PsnEntryModel finalEntry)
            {
                return finalEntry;
            }
            
            return null;
        }

        private void CopyXboxToClipboard(object sender, RoutedEventArgs e)
        {
            if (DataContext is MainMenuViewModel vm)
            {
                var selected = GetSelectedXboxEntry(sender);
                if (selected != null)
                {
                    var textToCopy = $"{selected.IPAddress ?? string.Empty} {selected.Port}";
                    Clipboard.SetText(textToCopy);
                    NotificationHelper.ShowNotification("IP Address and Port copied to clipboard", NotificationType.Success);
                }
                else
                {
                    NotificationHelper.ShowNotification("Please select a row to copy.", NotificationType.Warning);
                }
            }
        }

        private void CopyXboxRowToClipboard(object sender, RoutedEventArgs e)
        {
            if (DataContext is MainMenuViewModel vm)
            {
                var selected = GetSelectedXboxEntry(sender);
                if (selected != null)
                {
                    var rowText = $"{selected.Gamertag}\t{selected.DisplayName}\t{selected.Xuid}\t{selected.Presence}\t{selected.IPAddress}\t{selected.Port}\t{selected.Country}\t{selected.State}\t{selected.City}\t{selected.ISP}\t{selected.Packets}";
                    Clipboard.SetText(rowText);
                    NotificationHelper.ShowNotification("Row copied to clipboard", NotificationType.Success);
                }
                else
                {
                    NotificationHelper.ShowNotification("Please select a row to copy.", NotificationType.Warning);
                }
            }
        }

        private void ClearSelectedXboxRow(object sender, RoutedEventArgs e)
        {
            if (DataContext is MainMenuViewModel vm)
            {
                var selected = GetSelectedXboxEntry(sender);
                if (selected != null)
                {
                    vm.XboxEntries.Remove(selected);
                    NotificationHelper.ShowNotification("Row removed", NotificationType.Success);
                }
                else
                {
                    NotificationHelper.ShowNotification("Please select a row to remove.", NotificationType.Warning);
                }
            }
        }

        private void PingXbox(object sender, RoutedEventArgs e)
        {
            if (DataContext is MainMenuViewModel vm)
            {
                var selected = GetSelectedXboxEntry(sender);
                if (selected != null && !string.IsNullOrWhiteSpace(selected.IPAddress))
                {
                    Process.Start("CMD.exe", $"/K mode con lines=25 cols=60 & ping {selected.IPAddress} -t");
                }
            }
        }

        private void OpenPacketAnalyzerXbox(object sender, RoutedEventArgs e)
        {
            if (DataContext is MainMenuViewModel vm)
            {
                var selected = GetSelectedXboxEntry(sender);
                if (selected != null && !string.IsNullOrWhiteSpace(selected.IPAddress))
                {
                    var packets = vm.GetPacketsForIp(selected.IPAddress);
                    if (packets != null && packets.Count > 0)
                    {
                        var window = new Window
                        {
                            Title = "Packet Analyzer",
                            Width = 900,
                            Height = 600,
                            Owner = Window.GetWindow(this),
                            WindowStartupLocation = WindowStartupLocation.CenterOwner,
                            WindowStyle = WindowStyle.None,
                            ResizeMode = ResizeMode.CanResize,
                            AllowsTransparency = true,
                            Background = System.Windows.Media.Brushes.Transparent
                        };
                        // Wrap in border (PacketAnalyzerView has its own header)
                        var border = new Border
                        {
                            Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#1E1E1E")),
                            BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#3A3A3A")),
                            BorderThickness = new Thickness(1),
                            Child = new PacketAnalyzerView(packets)
                        };
                        window.Content = border;
                        window.ShowDialog();
                    }
                    else
                    {
                        NotificationHelper.ShowNotification("No packets found for this IP address.", NotificationType.Info);
                    }
                }
            }
        }

        private Models.XboxEntryModel? GetSelectedXboxEntry(object? sender = null)
        {
            DataGrid? dataGrid = null;
            
            // First try to get from context menu's placement target
            if (sender is MenuItem menuItem)
            {
                var contextMenu = menuItem.Parent as ContextMenu;
                if (contextMenu?.PlacementTarget is DataGrid dg)
                {
                    dataGrid = dg;
                    // Try to find and select the row under the context menu
                    if (contextMenu.PlacementTarget is FrameworkElement element)
                    {
                        var row = FindVisualParent<DataGridRow>(element);
                        if (row != null && row.Item is Models.XboxEntryModel rowEntry)
                        {
                            dataGrid.SelectedItem = rowEntry;
                            return rowEntry;
                        }
                    }
                    // If row is already selected, return it
                    if (dataGrid.SelectedItem is Models.XboxEntryModel selectedEntry)
                    {
                        return selectedEntry;
                    }
                }
            }
            
            // Fallback: Find the DataGrid in the Xbox tab
            if (dataGrid == null && MainTabControl != null)
            {
                // Find Xbox tab by header
                foreach (TabItem tabItem in MainTabControl.Items)
                {
                    if (tabItem.Header?.ToString() == "Xbox" && tabItem.Content is Grid grid)
                    {
                        dataGrid = grid.Children.OfType<DataGrid>().FirstOrDefault();
                        break;
                    }
                }
            }
            
            if (dataGrid?.SelectedItem is Models.XboxEntryModel finalEntry)
            {
                return finalEntry;
            }
            
            return null;
        }

        private void AddWindowControls(Window window)
        {
            // Wrap content in a Border with background
            var border = new Border
            {
                Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#1E1E1E")),
                BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#3A3A3A")),
                BorderThickness = new Thickness(1)
            };

            var grid = new Grid();
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });

            // Title Bar
            var titleBar = new Border
            {
                Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#1E1E1E")),
                BorderThickness = new Thickness(0),
                Padding = new Thickness(20, 12, 20, 12)
            };
            Grid.SetRow(titleBar, 0);

            var titleGrid = new Grid();
            var titleText = new TextBlock
            {
                Text = window.Title,
                FontSize = 16,
                FontWeight = FontWeights.SemiBold,
                Foreground = Brushes.White,
                VerticalAlignment = VerticalAlignment.Center,
                HorizontalAlignment = HorizontalAlignment.Center,
                IsHitTestVisible = false
            };

            var buttonPanel = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                HorizontalAlignment = HorizontalAlignment.Right,
                IsHitTestVisible = true
            };

            // Minimize Button
            var minimizeBtn = new Button
            {
                Width = 45,
                Height = 34,
                Background = Brushes.Transparent,
                BorderThickness = new Thickness(0),
                Cursor = Cursors.Hand,
                Focusable = false
            };
            minimizeBtn.Click += (s, e) => window.WindowState = WindowState.Minimized;
            minimizeBtn.Content = new TextBlock { Text = "−", FontSize = 16, FontWeight = FontWeights.Normal, Foreground = Brushes.White, VerticalAlignment = VerticalAlignment.Center, HorizontalAlignment = HorizontalAlignment.Center, IsHitTestVisible = false };
            minimizeBtn.MouseEnter += (s, e) => minimizeBtn.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#2A2A2A"));
            minimizeBtn.MouseLeave += (s, e) => minimizeBtn.Background = Brushes.Transparent;

            // No Maximize Button - window is non-resizable

            // Close Button
            var closeBtn = new Button
            {
                Width = 45,
                Height = 34,
                Background = Brushes.Transparent,
                BorderThickness = new Thickness(0),
                Cursor = Cursors.Hand,
                Focusable = false
            };
            closeBtn.Click += (s, e) => window.Close();
            closeBtn.Content = new TextBlock { Text = "✕", FontSize = 14, FontWeight = FontWeights.Normal, Foreground = Brushes.White, VerticalAlignment = VerticalAlignment.Center, HorizontalAlignment = HorizontalAlignment.Center, IsHitTestVisible = false };
            closeBtn.MouseEnter += (s, e) => closeBtn.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#E81123"));
            closeBtn.MouseLeave += (s, e) => closeBtn.Background = Brushes.Transparent;

            buttonPanel.Children.Add(minimizeBtn);
            buttonPanel.Children.Add(closeBtn);

            // No drag area - window is non-movable

            titleGrid.Children.Add(titleText);
            titleGrid.Children.Add(buttonPanel);
            titleBar.Child = titleGrid;

            // Content area
            var contentBorder = new Border();
            Grid.SetRow(contentBorder, 1);
            if (window.Content is UIElement content)
            {
                window.Content = null;
                contentBorder.Child = content;
            }

            grid.Children.Add(titleBar);
            grid.Children.Add(contentBorder);
            border.Child = grid;
            window.Content = border;
        }

        private void TabControl_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (sender is TabControl tabControl && PsnTextBoxesPanel != null)
            {
                // Show panel only on the PlayStation tab (index 3, since it's zero-based)
                // Tab order: Filtered Games (0), Other Info (1), Xbox (2), PlayStation (3), Tool (4)
                if (tabControl.SelectedIndex == 3)
                {
                    PsnTextBoxesPanel.Visibility = Visibility.Visible;
                }
                else
                {
                    PsnTextBoxesPanel.Visibility = Visibility.Collapsed;
                }
            }
        }

        private void ManualHostInput_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                if (DataContext is MainMenuViewModel viewModel && viewModel.AddManualHostCommand.CanExecute(null))
                {
                    viewModel.AddManualHostCommand.Execute(null);
                }
            }
        }
    }
}

