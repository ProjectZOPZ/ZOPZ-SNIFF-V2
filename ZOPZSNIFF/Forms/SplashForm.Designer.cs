using Guna.UI2.WinForms;
using System.ComponentModel;

namespace ZOPZ_SNIFF.Menus
{
    partial class SplashForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private IContainer components;
        private Label label1;
        private Guna2DragControl guna2DragControl1;
        private System.Windows.Forms.Timer timer1;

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
            components = new Container();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            ComponentResourceManager resources = new ComponentResourceManager(typeof(SplashForm));
            timer1 = new System.Windows.Forms.Timer(components);
            label1 = new Label();
            guna2DragControl1 = new Guna2DragControl(components);
            guna2CustomGradientPanel1 = new Guna2CustomGradientPanel();
            guna2ProgressBar1 = new Guna2ProgressBar();
            guna2CustomGradientPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // timer1
            // 
            timer1.Enabled = true;
            timer1.Interval = 10000;
            // 
            // label1
            // 
            label1.BackColor = Color.FromArgb(10, 10, 10);
            label1.Dock = DockStyle.Fill;
            label1.Font = new Font("Segoe UI", 26.25F, FontStyle.Bold);
            label1.ForeColor = Color.WhiteSmoke;
            label1.Location = new Point(0, 0);
            label1.Name = "label1";
            label1.Size = new Size(685, 300);
            label1.TabIndex = 0;
            label1.Text = "ZOPZ SNIFF";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            label1.Click += label1_Click;
            // 
            // guna2DragControl1
            // 
            guna2DragControl1.DockIndicatorTransparencyValue = 0.6D;
            guna2DragControl1.TargetControl = label1;
            guna2DragControl1.TransparentWhileDrag = false;
            // 
            // guna2CustomGradientPanel1
            // 
            guna2CustomGradientPanel1.Controls.Add(guna2ProgressBar1);
            guna2CustomGradientPanel1.CustomizableEdges = customizableEdges3;
            guna2CustomGradientPanel1.FillColor = Color.Transparent;
            guna2CustomGradientPanel1.FillColor2 = Color.Transparent;
            guna2CustomGradientPanel1.FillColor3 = Color.Transparent;
            guna2CustomGradientPanel1.FillColor4 = Color.Transparent;
            guna2CustomGradientPanel1.Location = new Point(42, 190);
            guna2CustomGradientPanel1.Name = "guna2CustomGradientPanel1";
            guna2CustomGradientPanel1.ShadowDecoration.CustomizableEdges = customizableEdges4;
            guna2CustomGradientPanel1.Size = new Size(612, 10);
            guna2CustomGradientPanel1.TabIndex = 1;
            // 
            // guna2ProgressBar1
            // 
            guna2ProgressBar1.BorderColor = Color.FromArgb(15, 15, 15);
            guna2ProgressBar1.CustomizableEdges = customizableEdges1;
            guna2ProgressBar1.Dock = DockStyle.Fill;
            guna2ProgressBar1.FillColor = Color.FromArgb(15, 15, 15);
            guna2ProgressBar1.Location = new Point(0, 0);
            guna2ProgressBar1.Name = "guna2ProgressBar1";
            guna2ProgressBar1.ProgressColor = Color.WhiteSmoke;
            guna2ProgressBar1.ProgressColor2 = Color.WhiteSmoke;
            guna2ProgressBar1.ShadowDecoration.CustomizableEdges = customizableEdges2;
            guna2ProgressBar1.Size = new Size(612, 10);
            guna2ProgressBar1.TabIndex = 2;
            guna2ProgressBar1.Text = "guna2ProgressBar1";
            guna2ProgressBar1.TextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault;
            // 
            // SplashForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(10, 10, 10);
            ClientSize = new Size(685, 300);
            Controls.Add(guna2CustomGradientPanel1);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "SplashForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "ZOPZ SNIFF";
            Load += SplashForm_Load;
            guna2CustomGradientPanel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Guna2CustomGradientPanel guna2CustomGradientPanel1;
        private Guna2ProgressBar guna2ProgressBar1;
    }
}