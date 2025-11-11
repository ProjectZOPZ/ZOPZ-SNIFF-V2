using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using ZOPZSNIFF_WPF.Helpers;
using ZOPZSNIFF_WPF.ViewModels;
using ZOPZSNIFF_WPF.Views;

namespace ZOPZSNIFF_WPF.Views
{
    public partial class XboxPartyOptionsView : Window
    {
        public XboxPartyOptionsView()
        {
            InitializeComponent();
            StateChanged += XboxPartyOptionsView_StateChanged;
        }

        public XboxPartyOptionsView(string authorizationToken) : this()
        {
            DataContext = new XboxPartyOptionsViewModel(authorizationToken);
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

        private void XboxPartyOptionsView_StateChanged(object sender, EventArgs e)
        {
            if (MaximizeIcon != null)
            {
                MaximizeIcon.Text = WindowState == WindowState.Maximized ? "❐" : "☐";
            }
        }

        private void CopyPartyMemberRow_Click(object sender, RoutedEventArgs e)
        {
            if (DataContext is XboxPartyOptionsViewModel vm)
            {
                // Get the DataGrid from the context menu's placement target
                if (sender is MenuItem menuItem)
                {
                    var contextMenu = menuItem.Parent as ContextMenu;
                    if (contextMenu?.PlacementTarget is DataGrid dataGrid)
                    {
                        if (dataGrid.SelectedItem is XboxPartyOptionsViewModel.PartyMember partyMember)
                        {
                            // Copy the party member data to clipboard
                            var textToCopy = $"{partyMember.Gamertag}\t{partyMember.Role}\t{partyMember.Xuid}";
                            try
                            {
                                Clipboard.SetText(textToCopy);
                                NotificationHelper.ShowNotification("Party member data copied to clipboard!", NotificationType.Success);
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
    }
}
