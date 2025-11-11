using System;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace ZOPZ_SNIFF.Forms
{
    public partial class AddLabelForm : Form
    {

        public string LabelName { get; private set; } = "";
        public string IPAddress { get; private set; } = "";

        public AddLabelForm()
        {
            InitializeComponent();
        }


        private static bool ValidateIP(string value)
        {
            value = value.Trim();
            return new Regex(@"^((25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?)\.){3}(25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?)$").IsMatch(value);
        }

        private void AddLabelForm_Load(object sender, EventArgs e)
        {
            this.Text = string.Empty;
            this.ControlBox = false;
            this.MaximizedBounds = Screen.FromHandle(this.Handle).WorkingArea;
        }

        private void okButton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(nameBox.Text))
            {
                MessageBox.Show("Please enter a label name.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!ValidateIP(ipBox.Text))
            {
                MessageBox.Show("Invalid IP address.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            LabelName = nameBox.Text.Trim();
            IPAddress = ipBox.Text.Trim();
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void cancelButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
