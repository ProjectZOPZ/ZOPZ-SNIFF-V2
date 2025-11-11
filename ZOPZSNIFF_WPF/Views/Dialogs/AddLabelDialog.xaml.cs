using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using ZOPZSNIFF_WPF.Helpers;
using ZOPZSNIFF_WPF.Views;

namespace ZOPZSNIFF_WPF.Views.Dialogs
{
    public partial class AddLabelDialog : Window
    {
        public string LabelName { get; private set; } = string.Empty;
        public string IPAddress { get; private set; } = string.Empty;

        public AddLabelDialog()
        {
            InitializeComponent();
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
            
            // Check if click is in the close button area (top right, 20px from right)
            if (position.Y <= 34 && position.X >= ActualWidth - 20)
            {
                // Close button (Right 0, Width 20)
                Close();
                e.Handled = true;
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

        private static bool ValidateIP(string value)
        {
            value = value.Trim();
            return new Regex(@"^((25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?)\.){3}(25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?)$").IsMatch(value);
        }

        private void OKButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NameTextBox.Text))
            {
                NotificationHelper.ShowNotification("Please enter a label name.", NotificationType.Error);
                return;
            }

            if (!ValidateIP(IPTextBox.Text))
            {
                NotificationHelper.ShowNotification("Invalid IP address.", NotificationType.Error);
                return;
            }

            LabelName = NameTextBox.Text.Trim();
            IPAddress = IPTextBox.Text.Trim();
            DialogResult = true;
            Close();
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}

