using System;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using ZOPZSNIFF_WPF.Helpers;
using ZOPZSNIFF_WPF.ViewModels;
using ZOPZSNIFF_WPF.Views;

namespace ZOPZSNIFF_WPF.Views
{
    public partial class SettingsView : Window
    {
        public SettingsView()
        {
            InitializeComponent();
            var viewModel = new SettingsViewModel();
            DataContext = viewModel;
            
            // Subscribe to chat messages collection changes to auto-scroll
            viewModel.ChatMessages.CollectionChanged += (s, e) =>
            {
                if (ChatScrollViewer != null)
                {
                    // Delay scroll to ensure UI is updated
                    Dispatcher.BeginInvoke(new Action(() =>
                    {
                        ChatScrollViewer.ScrollToEnd();
                    }), System.Windows.Threading.DispatcherPriority.Loaded);
                }
            };
            
            // Auto-connect to chat
            Loaded += async (s, e) =>
            {
                if (!viewModel.IsChatConnected)
                {
                    await viewModel.ConnectChatAsync();
                }
            };
        }

        private void TitleBar_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ButtonState == MouseButtonState.Pressed)
            {
                DragMove();
            }
        }

        private void MinimizeButton_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            WindowState = WindowState.Minimized;
        }

        private void MaximizeButton_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (WindowState == WindowState.Maximized)
            {
                WindowState = WindowState.Normal;
                MaximizeIcon.Text = "☐";
            }
            else
            {
                WindowState = WindowState.Maximized;
                MaximizeIcon.Text = "❐";
            }
        }

        private void CloseButton_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            Close();
        }

        private void WindowButton_MouseEnter(object sender, MouseEventArgs e)
        {
            if (sender is Border border)
            {
                border.Background = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromArgb(51, 255, 255, 255)); // #33FFFFFF
            }
        }

        private void WindowButton_MouseLeave(object sender, MouseEventArgs e)
        {
            if (sender is Border border)
            {
                border.Background = System.Windows.Media.Brushes.Transparent;
            }
        }

        private void CloseButton_MouseEnter(object sender, MouseEventArgs e)
        {
            if (sender is Border border)
            {
                border.Background = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromArgb(255, 232, 17, 35)); // #E81123
            }
        }

        private void CloseButton_MouseLeave(object sender, MouseEventArgs e)
        {
            if (sender is Border border)
            {
                border.Background = System.Windows.Media.Brushes.Transparent;
            }
        }


        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            // Handle logout - you may want to navigate back to login or close the app
            if (Application.Current.MainWindow is MainWindow mainWindow)
            {
                mainWindow.NavigateToLogin();
            }
            Close();
        }

        private void OpenLogFileButton_Click(object sender, RoutedEventArgs e)
        {
            // Open log file - implement as needed
            try
            {
                System.Diagnostics.Process.Start("explorer.exe", System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "logs"));
            }
            catch
            {
                // Handle error
            }
        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            // Disconnect chat on window close
            if (DataContext is SettingsViewModel vm)
            {
                vm.DisconnectChatCommand.Execute(null);
            }
        }

        private void PortFilter_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter && DataContext is SettingsViewModel vm)
            {
                vm.AddPortCommand.Execute(null);
                e.Handled = true;
            }
        }

        private void ISPFilter_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter && DataContext is SettingsViewModel vm)
            {
                vm.AddISPCommand.Execute(null);
                e.Handled = true;
            }
        }

        private void ChatMessage_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter && DataContext is SettingsViewModel vm)
            {
                if (vm.SendChatMessageCommand.CanExecute(null))
                {
                    vm.SendChatMessageCommand.Execute(null);
                }
                e.Handled = true;
            }
        }

        private void CopyLabel_Click(object sender, RoutedEventArgs e)
        {
            if (DataContext is SettingsViewModel vm)
            {
                // Get the DataGrid from the context menu's placement target
                if (sender is MenuItem menuItem)
                {
                    var contextMenu = menuItem.Parent as ContextMenu;
                    if (contextMenu?.PlacementTarget is DataGrid dataGrid)
                    {
                        if (dataGrid.SelectedItem is ViewModels.LabelItem labelItem)
                        {
                            // Copy the label data to clipboard
                            var textToCopy = $"{labelItem.Name}\t{labelItem.IPAddress}";
                            try
                            {
                                Clipboard.SetText(textToCopy);
                                NotificationHelper.ShowNotification("Label data copied to clipboard!", NotificationType.Success);
                            }
                            catch (Exception ex)
                            {
                                NotificationHelper.ShowNotification($"Failed to copy to clipboard: {ex.Message}", NotificationType.Error);
                            }
                        }
                        else
                        {
                            NotificationHelper.ShowNotification("Please select a row to copy.", NotificationType.Warning);
                        }
                    }
                }
            }
        }

        private void ClearSelectedLabelRow(object sender, RoutedEventArgs e)
        {
            if (DataContext is SettingsViewModel vm)
            {
                if (sender is MenuItem menuItem)
                {
                    var contextMenu = menuItem.Parent as ContextMenu;
                    if (contextMenu?.PlacementTarget is DataGrid dataGrid)
                    {
                        if (dataGrid.SelectedItem is ViewModels.LabelItem labelItem)
                        {
                            vm.DeleteLabelCommand.Execute(labelItem);
                        }
                    }
                }
            }
        }

        private void LabelSearch_KeyDown(object sender, KeyEventArgs e)
        {
            // Search is handled automatically via binding
        }

        private void RemovePort_Click(object sender, RoutedEventArgs e)
        {
            if (sender is MaterialDesignThemes.Wpf.Chip chip && chip.DataContext is ViewModels.PortChipItem portItem)
            {
                if (DataContext is SettingsViewModel vm)
                {
                    vm.RemovePortCommand.Execute(portItem.Port);
                }
            }
        }

        private void RemoveISP_Click(object sender, RoutedEventArgs e)
        {
            if (sender is MaterialDesignThemes.Wpf.Chip chip && chip.DataContext is ViewModels.IspChipItem ispItem)
            {
                if (DataContext is SettingsViewModel vm)
                {
                    vm.RemoveISPCommand.Execute(ispItem.ISP);
                }
            }
        }

        private void EmojiButton_Click(object sender, RoutedEventArgs e)
        {
            if (EmojiPopup != null)
            {
                EmojiPopup.IsOpen = !EmojiPopup.IsOpen;
            }
        }

        private void EmojiPicker_EmojiSelected(object? sender, string emoji)
        {
            if (DataContext is SettingsViewModel vm && ChatMessageTextBox != null)
            {
                var currentText = vm.ChatMessageText ?? string.Empty;
                vm.ChatMessageText = currentText + emoji;
                ChatMessageTextBox.Focus();
                ChatMessageTextBox.CaretIndex = vm.ChatMessageText.Length;
            }
            if (EmojiPopup != null)
            {
                EmojiPopup.IsOpen = false;
            }
        }
    }

}
