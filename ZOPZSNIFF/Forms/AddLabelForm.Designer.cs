namespace ZOPZ_SNIFF.Forms
{
    partial class AddLabelForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges5 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges6 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges7 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges8 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AddLabelForm));
            nameBox = new Guna.UI2.WinForms.Guna2TextBox();
            ipBox = new Guna.UI2.WinForms.Guna2TextBox();
            okButton = new Guna.UI2.WinForms.Guna2Button();
            cancelButton = new Guna.UI2.WinForms.Guna2Button();
            label1 = new Label();
            SuspendLayout();
            // 
            // nameBox
            // 
            nameBox.Animated = true;
            nameBox.BackColor = Color.FromArgb(30, 30, 30);
            nameBox.BorderColor = Color.FromArgb(30, 30, 30);
            nameBox.CustomizableEdges = customizableEdges1;
            nameBox.DefaultText = "";
            nameBox.DisabledState.BorderColor = Color.FromArgb(208, 208, 208);
            nameBox.DisabledState.FillColor = Color.FromArgb(226, 226, 226);
            nameBox.DisabledState.ForeColor = Color.FromArgb(138, 138, 138);
            nameBox.DisabledState.PlaceholderForeColor = Color.FromArgb(138, 138, 138);
            nameBox.FillColor = Color.FromArgb(30, 30, 30);
            nameBox.FocusedState.BorderColor = Color.FromArgb(30, 30, 30);
            nameBox.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            nameBox.ForeColor = Color.White;
            nameBox.HoverState.BorderColor = Color.FromArgb(30, 30, 30);
            nameBox.Location = new Point(36, 100);
            nameBox.Name = "nameBox";
            nameBox.PasswordChar = '\0';
            nameBox.PlaceholderForeColor = Color.White;
            nameBox.PlaceholderText = "Label";
            nameBox.SelectedText = "";
            nameBox.ShadowDecoration.CustomizableEdges = customizableEdges2;
            nameBox.Size = new Size(360, 36);
            nameBox.Style = Guna.UI2.WinForms.Enums.TextBoxStyle.Material;
            nameBox.TabIndex = 5;
            // 
            // ipBox
            // 
            ipBox.Animated = true;
            ipBox.BackColor = Color.FromArgb(30, 30, 30);
            ipBox.BorderColor = Color.FromArgb(30, 30, 30);
            ipBox.CustomizableEdges = customizableEdges3;
            ipBox.DefaultText = "";
            ipBox.DisabledState.BorderColor = Color.FromArgb(208, 208, 208);
            ipBox.DisabledState.FillColor = Color.FromArgb(226, 226, 226);
            ipBox.DisabledState.ForeColor = Color.FromArgb(138, 138, 138);
            ipBox.DisabledState.PlaceholderForeColor = Color.FromArgb(138, 138, 138);
            ipBox.FillColor = Color.FromArgb(30, 30, 30);
            ipBox.FocusedState.BorderColor = Color.FromArgb(30, 30, 30);
            ipBox.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            ipBox.ForeColor = Color.White;
            ipBox.HoverState.BorderColor = Color.FromArgb(30, 30, 30);
            ipBox.Location = new Point(36, 45);
            ipBox.Name = "ipBox";
            ipBox.PasswordChar = '\0';
            ipBox.PlaceholderForeColor = Color.White;
            ipBox.PlaceholderText = "IP Address";
            ipBox.SelectedText = "";
            ipBox.ShadowDecoration.CustomizableEdges = customizableEdges4;
            ipBox.Size = new Size(360, 36);
            ipBox.Style = Guna.UI2.WinForms.Enums.TextBoxStyle.Material;
            ipBox.TabIndex = 4;
            // 
            // okButton
            // 
            okButton.Animated = true;
            okButton.BackColor = Color.FromArgb(30, 30, 30);
            okButton.BorderColor = Color.FromArgb(30, 30, 30);
            okButton.CustomizableEdges = customizableEdges5;
            okButton.DisabledState.BorderColor = Color.DarkGray;
            okButton.DisabledState.CustomBorderColor = Color.DarkGray;
            okButton.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            okButton.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            okButton.FillColor = Color.FromArgb(30, 30, 30);
            okButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            okButton.ForeColor = Color.White;
            okButton.Location = new Point(36, 167);
            okButton.Name = "okButton";
            okButton.ShadowDecoration.CustomizableEdges = customizableEdges6;
            okButton.Size = new Size(150, 36);
            okButton.TabIndex = 6;
            okButton.Text = "OK";
            okButton.Click += okButton_Click;
            // 
            // cancelButton
            // 
            cancelButton.Animated = true;
            cancelButton.BackColor = Color.FromArgb(30, 30, 30);
            cancelButton.BorderColor = Color.FromArgb(30, 30, 30);
            cancelButton.CustomizableEdges = customizableEdges7;
            cancelButton.DisabledState.BorderColor = Color.DarkGray;
            cancelButton.DisabledState.CustomBorderColor = Color.DarkGray;
            cancelButton.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            cancelButton.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            cancelButton.FillColor = Color.FromArgb(30, 30, 30);
            cancelButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            cancelButton.ForeColor = Color.White;
            cancelButton.Location = new Point(246, 167);
            cancelButton.Name = "cancelButton";
            cancelButton.ShadowDecoration.CustomizableEdges = customizableEdges8;
            cancelButton.Size = new Size(150, 36);
            cancelButton.TabIndex = 7;
            cancelButton.Text = "Cancel";
            cancelButton.Click += cancelButton_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.FlatStyle = FlatStyle.Flat;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label1.ForeColor = Color.White;
            label1.Location = new Point(3, 9);
            label1.Name = "label1";
            label1.Size = new Size(136, 15);
            label1.TabIndex = 8;
            label1.Text = "ZOPZ SNIFF | Add Label";
            // 
            // AddLabelForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(15, 15, 15);
            ClientSize = new Size(434, 242);
            Controls.Add(label1);
            Controls.Add(cancelButton);
            Controls.Add(okButton);
            Controls.Add(nameBox);
            Controls.Add(ipBox);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "AddLabelForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "AddLabelForm";
            Load += AddLabelForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Guna.UI2.WinForms.Guna2TextBox nameBox;
        private Guna.UI2.WinForms.Guna2TextBox ipBox;
        private Guna.UI2.WinForms.Guna2Button okButton;
        private Guna.UI2.WinForms.Guna2Button cancelButton;
        private Label label1;
    }
}