using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using ZOPZSNIFF_WPF.Helpers;
using ZOPZSNIFF_WPF.Views;

namespace ZOPZSNIFF_WPF.Views.Dialogs
{
    public partial class MessageAlertWindow : Window
    {
        public string Message { get; set; } = string.Empty;

        public MessageAlertWindow(string title, string message)
        {
            Title = title;
            Message = message;
            InitializeComponent();
            DataContext = this;
            StateChanged += MessageAlertWindow_StateChanged;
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

        private void MessageAlertWindow_StateChanged(object sender, EventArgs e)
        {
            if (MaximizeIcon != null)
            {
                MaximizeIcon.Text = WindowState == WindowState.Maximized ? "❐" : "☐";
            }
        }

        private void CopyButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Clipboard.SetText(Message);
                NotificationHelper.ShowNotification("Message copied to clipboard!", NotificationType.Success);
            }
            catch (Exception ex)
            {
                NotificationHelper.ShowNotification($"Failed to copy: {ex.Message}", NotificationType.Error);
            }
        }

        private void OKButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        public static void Show(string title, string message, Window? owner = null)
        {
            var window = new MessageAlertWindow(title, message);
            
            // If no owner specified, try to find the active window or a tool window
            if (owner == null)
            {
                // First try to find active window (excluding MainWindow)
                owner = Application.Current.Windows.OfType<Window>()
                    .FirstOrDefault(w => w.IsActive && w != Application.Current.MainWindow);
                
                // If no active window, try to find XboxPartyOptionsView, PlayStationToolView, or RecView
                if (owner == null)
                {
                    owner = Application.Current.Windows.OfType<XboxPartyOptionsView>().FirstOrDefault() as Window ??
                           Application.Current.Windows.OfType<PlayStationToolView>().FirstOrDefault() as Window ??
                           Application.Current.Windows.OfType<RecView>().FirstOrDefault() as Window;
                }
            }
            
            if (owner != null)
            {
                window.Owner = owner;
                // Position at the same location as the owner window
                window.WindowStartupLocation = WindowStartupLocation.Manual;
                window.Left = owner.Left;
                window.Top = owner.Top;
            }
            else
            {
                // Fallback to center owner if no window found
                window.WindowStartupLocation = WindowStartupLocation.CenterOwner;
            }
            
            window.ShowDialog();
        }
    }
}
