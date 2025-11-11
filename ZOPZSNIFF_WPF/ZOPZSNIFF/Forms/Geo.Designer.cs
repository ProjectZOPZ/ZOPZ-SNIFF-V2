using Guna.UI2.WinForms;
using Guna.UI2.WinForms.Enums;
using Guna.UI2.WinForms.Suite;
using System.ComponentModel;

namespace ZOPZ_SNIFF.Menus
{
    partial class Geo
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private IContainer components = null;
        private Panel panel1;
        private Guna2ControlBox guna2ControlBox3;
        private Guna2ControlBox guna2ControlBox2;
        private Guna2ControlBox guna2ControlBox1;
        private Label label1;
        private Guna2TabControl guna2TabControl1;
        private TabPage tabPage1;
        private TabPage tabPage2;
        private TabPage tabPage3;
        private Guna2TextBox guna2TextBox1;
        private Guna2TextBox guna2TextBox3;
        private Guna2TextBox guna2TextBox2;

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
            CustomizableEdges customizableEdges1 = new CustomizableEdges();
            CustomizableEdges customizableEdges2 = new CustomizableEdges();
            CustomizableEdges customizableEdges3 = new CustomizableEdges();
            CustomizableEdges customizableEdges4 = new CustomizableEdges();
            CustomizableEdges customizableEdges5 = new CustomizableEdges();
            CustomizableEdges customizableEdges6 = new CustomizableEdges();
            CustomizableEdges customizableEdges7 = new CustomizableEdges();
            CustomizableEdges customizableEdges8 = new CustomizableEdges();
            CustomizableEdges customizableEdges9 = new CustomizableEdges();
            CustomizableEdges customizableEdges10 = new CustomizableEdges();
            CustomizableEdges customizableEdges11 = new CustomizableEdges();
            CustomizableEdges customizableEdges12 = new CustomizableEdges();
            ComponentResourceManager resources = new ComponentResourceManager(typeof(Geo));
            panel1 = new Panel();
            guna2ControlBox3 = new Guna2ControlBox();
            guna2ControlBox2 = new Guna2ControlBox();
            guna2ControlBox1 = new Guna2ControlBox();
            label1 = new Label();
            guna2TabControl1 = new Guna2TabControl();
            tabPage1 = new TabPage();
            guna2vScrollBar5 = new Guna2VScrollBar();
            panel2 = new Panel();
            guna2TextBox1 = new Guna2TextBox();
            tabPage2 = new TabPage();
            guna2vScrollBar4 = new Guna2VScrollBar();
            panel4 = new Panel();
            guna2TextBox2 = new Guna2TextBox();
            tabPage3 = new TabPage();
            guna2vScrollBar1 = new Guna2VScrollBar();
            panel3 = new Panel();
            guna2TextBox3 = new Guna2TextBox();
            panel1.SuspendLayout();
            guna2TabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            tabPage2.SuspendLayout();
            tabPage3.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(10, 10, 10);
            panel1.Controls.Add(guna2ControlBox3);
            panel1.Controls.Add(guna2ControlBox2);
            panel1.Controls.Add(guna2ControlBox1);
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(711, 34);
            panel1.TabIndex = 2;
            // 
            // guna2ControlBox3
            // 
            guna2ControlBox3.BackColor = Color.FromArgb(10, 10, 10);
            guna2ControlBox3.ControlBoxStyle = ControlBoxStyle.Custom;
            guna2ControlBox3.ControlBoxType = ControlBoxType.MinimizeBox;
            guna2ControlBox3.CustomizableEdges = customizableEdges1;
            guna2ControlBox3.Dock = DockStyle.Right;
            guna2ControlBox3.FillColor = Color.FromArgb(10, 10, 10);
            guna2ControlBox3.IconColor = Color.White;
            guna2ControlBox3.Location = new Point(576, 0);
            guna2ControlBox3.Name = "guna2ControlBox3";
            guna2ControlBox3.ShadowDecoration.CustomizableEdges = customizableEdges2;
            guna2ControlBox3.Size = new Size(45, 34);
            guna2ControlBox3.TabIndex = 5;
            // 
            // guna2ControlBox2
            // 
            guna2ControlBox2.BackColor = Color.FromArgb(10, 10, 10);
            guna2ControlBox2.ControlBoxStyle = ControlBoxStyle.Custom;
            guna2ControlBox2.ControlBoxType = ControlBoxType.MaximizeBox;
            guna2ControlBox2.CustomizableEdges = customizableEdges3;
            guna2ControlBox2.Dock = DockStyle.Right;
            guna2ControlBox2.FillColor = Color.FromArgb(10, 10, 10);
            guna2ControlBox2.IconColor = Color.White;
            guna2ControlBox2.Location = new Point(621, 0);
            guna2ControlBox2.Name = "guna2ControlBox2";
            guna2ControlBox2.ShadowDecoration.CustomizableEdges = customizableEdges4;
            guna2ControlBox2.Size = new Size(45, 34);
            guna2ControlBox2.TabIndex = 4;
            // 
            // guna2ControlBox1
            // 
            guna2ControlBox1.BackColor = Color.FromArgb(10, 10, 10);
            guna2ControlBox1.ControlBoxStyle = ControlBoxStyle.Custom;
            guna2ControlBox1.CustomizableEdges = customizableEdges5;
            guna2ControlBox1.Dock = DockStyle.Right;
            guna2ControlBox1.FillColor = Color.FromArgb(10, 10, 10);
            guna2ControlBox1.IconColor = Color.White;
            guna2ControlBox1.Location = new Point(666, 0);
            guna2ControlBox1.Name = "guna2ControlBox1";
            guna2ControlBox1.ShadowDecoration.CustomizableEdges = customizableEdges6;
            guna2ControlBox1.Size = new Size(45, 34);
            guna2ControlBox1.TabIndex = 3;
            guna2ControlBox1.Click += guna2ControlBox1_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.FlatStyle = FlatStyle.Flat;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label1.ForeColor = Color.White;
            label1.Location = new Point(4, 9);
            label1.Name = "label1";
            label1.Size = new Size(126, 15);
            label1.TabIndex = 2;
            label1.Text = "ZOPZ SNIFF | Toolhub";
            // 
            // guna2TabControl1
            // 
            guna2TabControl1.Controls.Add(tabPage1);
            guna2TabControl1.Controls.Add(tabPage2);
            guna2TabControl1.Controls.Add(tabPage3);
            guna2TabControl1.Dock = DockStyle.Fill;
            guna2TabControl1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            guna2TabControl1.ItemSize = new Size(150, 40);
            guna2TabControl1.Location = new Point(0, 34);
            guna2TabControl1.Name = "guna2TabControl1";
            guna2TabControl1.SelectedIndex = 0;
            guna2TabControl1.Size = new Size(711, 392);
            guna2TabControl1.TabButtonHoverState.BorderColor = Color.Empty;
            guna2TabControl1.TabButtonHoverState.FillColor = Color.FromArgb(10, 10, 10);
            guna2TabControl1.TabButtonHoverState.Font = new Font("Segoe UI Semibold", 10F);
            guna2TabControl1.TabButtonHoverState.ForeColor = Color.White;
            guna2TabControl1.TabButtonHoverState.InnerColor = Color.FromArgb(10, 10, 10);
            guna2TabControl1.TabButtonIdleState.BorderColor = Color.Empty;
            guna2TabControl1.TabButtonIdleState.FillColor = Color.FromArgb(10, 10, 10);
            guna2TabControl1.TabButtonIdleState.Font = new Font("Segoe UI Semibold", 10F);
            guna2TabControl1.TabButtonIdleState.ForeColor = Color.White;
            guna2TabControl1.TabButtonIdleState.InnerColor = Color.FromArgb(10, 10, 10);
            guna2TabControl1.TabButtonImageAlign = HorizontalAlignment.Left;
            guna2TabControl1.TabButtonSelectedState.BorderColor = Color.Empty;
            guna2TabControl1.TabButtonSelectedState.FillColor = Color.FromArgb(10, 10, 10);
            guna2TabControl1.TabButtonSelectedState.Font = new Font("Segoe UI Semibold", 10F);
            guna2TabControl1.TabButtonSelectedState.ForeColor = Color.White;
            guna2TabControl1.TabButtonSelectedState.InnerColor = Color.FromArgb(94, 148, 255);
            guna2TabControl1.TabButtonSize = new Size(150, 40);
            guna2TabControl1.TabIndex = 7;
            guna2TabControl1.TabMenuBackColor = Color.FromArgb(10, 10, 10);
            guna2TabControl1.TabMenuOrientation = TabMenuOrientation.HorizontalTop;
            // 
            // tabPage1
            // 
            tabPage1.BackColor = Color.FromArgb(25, 25, 25);
            tabPage1.Controls.Add(guna2vScrollBar5);
            tabPage1.Controls.Add(panel2);
            tabPage1.Controls.Add(guna2TextBox1);
            tabPage1.Location = new Point(4, 44);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(703, 344);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "IP Lookup";
            // 
            // guna2vScrollBar5
            // 
            guna2vScrollBar5.BindingContainer = panel2;
            guna2vScrollBar5.FillColor = Color.FromArgb(10, 10, 10);
            guna2vScrollBar5.InUpdate = false;
            guna2vScrollBar5.LargeChange = 285;
            guna2vScrollBar5.Location = new Point(682, 39);
            guna2vScrollBar5.Maximum = 340;
            guna2vScrollBar5.Name = "guna2vScrollBar5";
            guna2vScrollBar5.ScrollbarSize = 18;
            guna2vScrollBar5.Size = new Size(18, 302);
            guna2vScrollBar5.SmallChange = 5;
            guna2vScrollBar5.TabIndex = 7;
            guna2vScrollBar5.ThumbColor = Color.FromArgb(25, 25, 25);
            guna2vScrollBar5.ThumbStyle = ThumbStyle.Inset;
            // 
            // panel2
            // 
            panel2.AutoScroll = true;
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(3, 39);
            panel2.Name = "panel2";
            panel2.Size = new Size(697, 302);
            panel2.TabIndex = 7;
            // 
            // guna2TextBox1
            // 
            guna2TextBox1.BackColor = Color.FromArgb(30, 30, 30);
            guna2TextBox1.BorderColor = Color.FromArgb(30, 30, 30);
            guna2TextBox1.CustomizableEdges = customizableEdges7;
            guna2TextBox1.DefaultText = "";
            guna2TextBox1.DisabledState.BorderColor = Color.FromArgb(208, 208, 208);
            guna2TextBox1.DisabledState.FillColor = Color.FromArgb(226, 226, 226);
            guna2TextBox1.DisabledState.ForeColor = Color.FromArgb(138, 138, 138);
            guna2TextBox1.DisabledState.PlaceholderForeColor = Color.FromArgb(138, 138, 138);
            guna2TextBox1.Dock = DockStyle.Top;
            guna2TextBox1.FillColor = Color.FromArgb(30, 30, 30);
            guna2TextBox1.FocusedState.BorderColor = Color.FromArgb(30, 30, 30);
            guna2TextBox1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            guna2TextBox1.ForeColor = Color.White;
            guna2TextBox1.HoverState.BorderColor = Color.FromArgb(30, 30, 30);
            guna2TextBox1.Location = new Point(3, 3);
            guna2TextBox1.Name = "guna2TextBox1";
            guna2TextBox1.PasswordChar = '\0';
            guna2TextBox1.PlaceholderForeColor = Color.White;
            guna2TextBox1.PlaceholderText = "IP Address";
            guna2TextBox1.SelectedText = "";
            guna2TextBox1.ShadowDecoration.CustomizableEdges = customizableEdges8;
            guna2TextBox1.Size = new Size(697, 36);
            guna2TextBox1.Style = TextBoxStyle.Material;
            guna2TextBox1.TabIndex = 6;
            guna2TextBox1.KeyDown += guna2TextBox1_KeyDown_1;
            // 
            // tabPage2
            // 
            tabPage2.BackColor = Color.FromArgb(25, 25, 25);
            tabPage2.Controls.Add(guna2vScrollBar4);
            tabPage2.Controls.Add(guna2TextBox2);
            tabPage2.Controls.Add(panel4);
            tabPage2.Location = new Point(4, 44);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(703, 344);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Username Resolver";
            // 
            // guna2vScrollBar4
            // 
            guna2vScrollBar4.BindingContainer = panel4;
            guna2vScrollBar4.FillColor = Color.FromArgb(10, 10, 10);
            guna2vScrollBar4.InUpdate = false;
            guna2vScrollBar4.LargeChange = 10;
            guna2vScrollBar4.Location = new Point(682, 39);
            guna2vScrollBar4.Name = "guna2vScrollBar4";
            guna2vScrollBar4.ScrollbarSize = 18;
            guna2vScrollBar4.Size = new Size(18, 302);
            guna2vScrollBar4.TabIndex = 7;
            guna2vScrollBar4.ThumbColor = Color.FromArgb(25, 25, 25);
            guna2vScrollBar4.ThumbStyle = ThumbStyle.Inset;
            // 
            // panel4
            // 
            panel4.AutoScroll = true;
            panel4.Dock = DockStyle.Bottom;
            panel4.Location = new Point(3, 39);
            panel4.Name = "panel4";
            panel4.Size = new Size(697, 302);
            panel4.TabIndex = 13;
            // 
            // guna2TextBox2
            // 
            guna2TextBox2.BackColor = Color.FromArgb(30, 30, 30);
            guna2TextBox2.BorderColor = Color.FromArgb(30, 30, 30);
            guna2TextBox2.CustomizableEdges = customizableEdges9;
            guna2TextBox2.DefaultText = "";
            guna2TextBox2.DisabledState.BorderColor = Color.FromArgb(208, 208, 208);
            guna2TextBox2.DisabledState.FillColor = Color.FromArgb(226, 226, 226);
            guna2TextBox2.DisabledState.ForeColor = Color.FromArgb(138, 138, 138);
            guna2TextBox2.DisabledState.PlaceholderForeColor = Color.FromArgb(138, 138, 138);
            guna2TextBox2.Dock = DockStyle.Top;
            guna2TextBox2.FillColor = Color.FromArgb(30, 30, 30);
            guna2TextBox2.FocusedState.BorderColor = Color.FromArgb(30, 30, 30);
            guna2TextBox2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            guna2TextBox2.ForeColor = Color.White;
            guna2TextBox2.HoverState.BorderColor = Color.FromArgb(30, 30, 30);
            guna2TextBox2.Location = new Point(3, 3);
            guna2TextBox2.Name = "guna2TextBox2";
            guna2TextBox2.PasswordChar = '\0';
            guna2TextBox2.PlaceholderForeColor = Color.White;
            guna2TextBox2.PlaceholderText = "Username";
            guna2TextBox2.SelectedText = "";
            guna2TextBox2.ShadowDecoration.CustomizableEdges = customizableEdges10;
            guna2TextBox2.Size = new Size(697, 36);
            guna2TextBox2.Style = TextBoxStyle.Material;
            guna2TextBox2.TabIndex = 8;
            guna2TextBox2.KeyDown += guna2TextBox2_KeyDown_1;
            // 
            // tabPage3
            // 
            tabPage3.BackColor = Color.FromArgb(25, 25, 25);
            tabPage3.Controls.Add(guna2vScrollBar1);
            tabPage3.Controls.Add(guna2TextBox3);
            tabPage3.Controls.Add(panel3);
            tabPage3.Location = new Point(4, 44);
            tabPage3.Name = "tabPage3";
            tabPage3.Padding = new Padding(3);
            tabPage3.Size = new Size(703, 344);
            tabPage3.TabIndex = 2;
            tabPage3.Text = "IP Resolver";
            // 
            // guna2vScrollBar1
            // 
            guna2vScrollBar1.BindingContainer = panel3;
            guna2vScrollBar1.FillColor = Color.FromArgb(10, 10, 10);
            guna2vScrollBar1.InUpdate = false;
            guna2vScrollBar1.LargeChange = 285;
            guna2vScrollBar1.Location = new Point(684, 42);
            guna2vScrollBar1.Maximum = 340;
            guna2vScrollBar1.Name = "guna2vScrollBar1";
            guna2vScrollBar1.ScrollbarSize = 16;
            guna2vScrollBar1.Size = new Size(16, 299);
            guna2vScrollBar1.SmallChange = 5;
            guna2vScrollBar1.TabIndex = 6;
            guna2vScrollBar1.ThumbColor = Color.FromArgb(25, 25, 25);
            guna2vScrollBar1.ThumbStyle = ThumbStyle.Inset;
            // 
            // panel3
            // 
            panel3.AutoScroll = true;
            panel3.Dock = DockStyle.Bottom;
            panel3.Location = new Point(3, 39);
            panel3.Name = "panel3";
            panel3.Size = new Size(697, 302);
            panel3.TabIndex = 12;
            // 
            // guna2TextBox3
            // 
            guna2TextBox3.BackColor = Color.FromArgb(30, 30, 30);
            guna2TextBox3.BorderColor = Color.FromArgb(30, 30, 30);
            guna2TextBox3.CustomizableEdges = customizableEdges11;
            guna2TextBox3.DefaultText = "";
            guna2TextBox3.DisabledState.BorderColor = Color.FromArgb(208, 208, 208);
            guna2TextBox3.DisabledState.FillColor = Color.FromArgb(226, 226, 226);
            guna2TextBox3.DisabledState.ForeColor = Color.FromArgb(138, 138, 138);
            guna2TextBox3.DisabledState.PlaceholderForeColor = Color.FromArgb(138, 138, 138);
            guna2TextBox3.Dock = DockStyle.Top;
            guna2TextBox3.FillColor = Color.FromArgb(30, 30, 30);
            guna2TextBox3.FocusedState.BorderColor = Color.FromArgb(30, 30, 30);
            guna2TextBox3.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            guna2TextBox3.ForeColor = Color.White;
            guna2TextBox3.HoverState.BorderColor = Color.FromArgb(30, 30, 30);
            guna2TextBox3.Location = new Point(3, 3);
            guna2TextBox3.Name = "guna2TextBox3";
            guna2TextBox3.PasswordChar = '\0';
            guna2TextBox3.PlaceholderForeColor = Color.White;
            guna2TextBox3.PlaceholderText = "IP Address";
            guna2TextBox3.SelectedText = "";
            guna2TextBox3.ShadowDecoration.CustomizableEdges = customizableEdges12;
            guna2TextBox3.Size = new Size(697, 36);
            guna2TextBox3.Style = TextBoxStyle.Material;
            guna2TextBox3.TabIndex = 10;
            guna2TextBox3.KeyDown += guna2TextBox3_KeyDown_1;
            // 
            // Geo
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(25, 25, 25);
            ClientSize = new Size(711, 426);
            Controls.Add(guna2TabControl1);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Geo";
            Text = "Geo";
            Load += Geo_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            guna2TabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            tabPage2.ResumeLayout(false);
            tabPage3.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
        private Panel panel2;
        private Guna2VScrollBar guna2vScrollBar5;
        private Guna2VScrollBar guna2vScrollBar4;
        private Guna2VScrollBar guna2vScrollBar1;
        private Panel panel3;
        private Panel panel4;
    }
}