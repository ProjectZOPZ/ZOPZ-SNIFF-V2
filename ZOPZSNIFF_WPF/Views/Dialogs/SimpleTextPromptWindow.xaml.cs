using System;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using ZOPZSNIFF_WPF.Helpers;
using ZOPZSNIFF_WPF.Views;

namespace ZOPZSNIFF_WPF.Views.Dialogs
{
    public partial class SimpleTextPromptWindow : Window
    {
        public string PromptText { get; set; } = "Enter value:";
        public string PlaceholderText { get; set; } = string.Empty;
        public string InputText { get; set; } = string.Empty;
        public Func<string, bool>? VerifyFunction { get; set; }

        public SimpleTextPromptWindow(string promptText = "Enter value:", string placeholderText = "")
        {
            PromptText = promptText;
            PlaceholderText = placeholderText;
            InitializeComponent();
            DataContext = this;
            InputTextBox.Focus();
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

        private void OKButton_Click(object sender, RoutedEventArgs e)
        {
            if (VerifyFunction != null)
            {
                if (!VerifyFunction(InputText))
                {
                    NotificationHelper.ShowNotification("Value Verification Error", NotificationType.Error);
                    return;
                }
            }
            DialogResult = true;
            Close();
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private void InputTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                OKButton_Click(sender, e);
                e.Handled = true;
            }
        }

        public static string? Show(string promptText = "Enter value:", string placeholderText = "", Func<string, bool>? verifyFunction = null)
        {
            var dialog = new SimpleTextPromptWindow(promptText, placeholderText)
            {
                VerifyFunction = verifyFunction
            };
            if (dialog.ShowDialog() == true)
            {
                return dialog.InputText;
            }
            return null;
        }
    }
}

