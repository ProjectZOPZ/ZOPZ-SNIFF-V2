using System.Windows;

namespace ZOPZ_Panel
{
    /// <summary>
    /// Interaction logic for AddLabelDialog.xaml
    /// </summary>
    public partial class AddLabelDialog : Window
    {
        public string IpAddress { get; private set; } = string.Empty;
        public string Label { get; private set; } = string.Empty;

        public AddLabelDialog()
        {
            InitializeComponent();
            
            // Set focus to IP Address textbox when dialog opens
            Loaded += (s, e) =>
            {
                if (IpAddressTextBox != null)
                {
                    IpAddressTextBox.Focus();
                }
            };
            
            // Handle Enter key to submit
            Loaded += (s, e) =>
            {
                if (IpAddressTextBox != null)
                {
                    IpAddressTextBox.KeyDown += (sender, args) =>
                    {
                        if (args.Key == System.Windows.Input.Key.Enter)
                        {
                            if (LabelTextBox != null)
                            {
                                LabelTextBox.Focus();
                            }
                            args.Handled = true;
                        }
                    };
                }
                
                if (LabelTextBox != null)
                {
                    LabelTextBox.KeyDown += (sender, args) =>
                    {
                        if (args.Key == System.Windows.Input.Key.Enter)
                        {
                            OkButton_Click(sender, args);
                            args.Handled = true;
                        }
                    };
                }
            };
        }

        private void OkButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (IpAddressTextBox != null)
                {
                    IpAddress = IpAddressTextBox.Text ?? string.Empty;
                }
                if (LabelTextBox != null)
                {
                    Label = LabelTextBox.Text ?? string.Empty;
                }
                DialogResult = true;
            }
            catch
            {
                DialogResult = false;
            }
            finally
            {
                Close();
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
