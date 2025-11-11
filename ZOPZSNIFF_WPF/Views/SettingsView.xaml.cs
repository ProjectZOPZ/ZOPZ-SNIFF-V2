using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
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
            DataContext = new SettingsViewModel();
            StateChanged += SettingsView_StateChanged;
        }

        private void TitleBar_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ButtonState == MouseButtonState.Pressed)
            {
                DragMove();
            }
        }

        private void WindowButtonsCanvas_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            var position = e.GetPosition(this);
            
            // Check if click is in the button area (top right, 70px from right for all 3 buttons)
            if (position.Y <= 34 && position.X >= ActualWidth - 70)
            {
                // Determine which button was clicked
                // Buttons are 20px wide, positioned at: Close (0), Maximize (25), Minimize (50) from right
                if (position.X >= ActualWidth - 70 && position.X < ActualWidth - 50)
                {
                    // Minimize button (Right 50, Width 20)
                    WindowState = WindowState.Minimized;
                    e.Handled = true;
                }
                else if (position.X >= ActualWidth - 45 && position.X < ActualWidth - 25)
                {
                    // Maximize button (Right 25, Width 20)
                    if (WindowState == WindowState.Maximized)
                    {
                        WindowState = WindowState.Normal;
                    }
                    else
                    {
                        WindowState = WindowState.Maximized;
                    }
                    e.Handled = true;
                }
                else if (position.X >= ActualWidth - 20)
                {
                    // Close button (Right 0, Width 20)
                    Close();
                    e.Handled = true;
                }
            }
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

        private void SettingsView_StateChanged(object sender, EventArgs e)
        {
            if (MaximizeIcon != null)
            {
                MaximizeIcon.Text = WindowState == WindowState.Maximized ? "❐" : "☐";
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
            // Cleanup if needed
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

        private void DeleteLabel_Click(object sender, RoutedEventArgs e)
        {
            if (DataContext is SettingsViewModel vm && sender is MenuItem)
            {
                if (sender is MenuItem item && item.DataContext is LabelItem label)
                {
                    vm.DeleteLabelCommand.Execute(label);
                }
            }
        }

        private void RemovePort_Click(object sender, RoutedEventArgs e)
        {
            if (DataContext is SettingsViewModel vm)
            {
                // Handle Chip delete event - the DataContext of the Chip is the PortChipItem
                if (sender is MaterialDesignThemes.Wpf.Chip chip && chip.DataContext is ViewModels.PortChipItem portItem)
                {
                    vm.RemovePort(portItem.Port);
                }
            }
        }

        private void RemoveISP_Click(object sender, RoutedEventArgs e)
        {
            if (DataContext is SettingsViewModel vm)
            {
                // Handle Chip delete event - the DataContext of the Chip is the IspChipItem
                if (sender is MaterialDesignThemes.Wpf.Chip chip && chip.DataContext is ViewModels.IspChipItem ispItem)
                {
                    vm.RemoveISP(ispItem.ISP);
                }
            }
        }

        private void FilterCheckBox_Checked(object sender, RoutedEventArgs e)
        {
            if (DataContext is SettingsViewModel vm && sender is System.Windows.Controls.CheckBox checkBox && checkBox.Tag is string filterName)
            {
                vm.ToggleFilter(filterName);
            }
        }

        private void FilterCheckBox_Unchecked(object sender, RoutedEventArgs e)
        {
            if (DataContext is SettingsViewModel vm && sender is System.Windows.Controls.CheckBox checkBox && checkBox.Tag is string filterName)
            {
                vm.ToggleFilter(filterName);
            }
        }

        private void ClearSelectedLabelRow(object sender, RoutedEventArgs e)
        {
            if (DataContext is SettingsViewModel vm)
            {
                // Find the DataGrid in the Labels tab
                var tabControl = FindName("TabControl") as System.Windows.Controls.TabControl;
                if (tabControl != null)
                {
                    var labelsTab = tabControl.Items.OfType<TabItem>().FirstOrDefault(t => t.Header?.ToString() == "Saved Labels");
                    if (labelsTab?.Content is Grid grid)
                    {
                        var dataGrid = grid.Children.OfType<DataGrid>().FirstOrDefault();
                        if (dataGrid?.SelectedItem is ViewModels.LabelItem labelItem)
                        {
                            // Remove the selected item from the collection
                            vm.Labels.Remove(labelItem);
                        }
                    }
                }
            }
        }

        private void LabelSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter && DataContext is SettingsViewModel vm)
            {
                // Filter labels based on search text
                // This is handled by the ViewModel's LabelSearchText property binding
                e.Handled = true;
            }
        }
    }
}

