using ZOPZ_SNIFF.Config;
using ZOPZ_SNIFF.Config.Configs;
using ZOPZ_SNIFF.Forms;
using ZOPZ_SNIFF.Json.Auth;
using Guna.UI2.WinForms;
using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ZOPZ_SNIFF.Menus
{
    public partial class SplashForm : Form
    {
        private UserInfo userInfo = Configuration.UserInfoConfig!;
        private string animatedText = "ZOPZ SNIFF";
        private int animatedIndex = 0;

        private System.Windows.Forms.Timer textTimer = new System.Windows.Forms.Timer();
        private System.Windows.Forms.Timer glowTimer = new System.Windows.Forms.Timer();
        private System.Windows.Forms.Timer progressTimer = new System.Windows.Forms.Timer();

        private int glowStep = 0;
        private bool glowUp = true;

        public SplashForm()
        {
            InitializeComponent();
            this.Text = string.Empty;
            this.ControlBox = false;
            this.MaximizedBounds = Screen.FromHandle(this.Handle).WorkingArea;
            this.StartPosition = FormStartPosition.CenterScreen;

            // Set label text white
            label1.ForeColor = Color.White;


            // Timers
            textTimer.Interval = 120;
            textTimer.Tick += TextTimer_Tick;

            glowTimer.Interval = 80;
            glowTimer.Tick += GlowTimer_Tick;

            progressTimer.Interval = 40;
            progressTimer.Tick += ProgressTimer_Tick;

            // Fade-in effect
            this.Opacity = 0;
            var fadeTimer = new System.Windows.Forms.Timer { Interval = 40 };
            fadeTimer.Tick += (s, e) =>
            {
                if (this.Opacity < 1)
                    this.Opacity += 0.05;
                else
                    fadeTimer.Stop();
            };
            fadeTimer.Start();

            this.Load += SplashForm_Load;
            this.Resize += SplashForm_Resize;
        }

        private void SplashForm_Load(object sender, EventArgs e)
        {
            animatedIndex = 0;
            label1.Text = "";
            textTimer.Start();
            glowTimer.Start();
            progressTimer.Start();
        }

        private void SplashForm_Resize(object sender, EventArgs e)
        {
        }

        private void TextTimer_Tick(object? sender, EventArgs e)
        {
            if (animatedIndex < animatedText.Length)
            {
                label1.Text += animatedText[animatedIndex];
                animatedIndex++;
            }
            else
            {
                textTimer.Stop();
            }
        }

        private void GlowTimer_Tick(object? sender, EventArgs e)
        {
            if (glowUp)
            {
                glowStep += 10;
                if (glowStep >= 255) { glowStep = 255; glowUp = false; }
            }
            else
            {
                glowStep -= 10;
                if (glowStep <= 100) { glowStep = 100; glowUp = true; }
            }

            // White glow
            label1.ForeColor = Color.FromArgb(glowStep, 255, 255, 255);
        }

        private async void ProgressTimer_Tick(object? sender, EventArgs e)
        {
            if (guna2ProgressBar1.Value < 100)
            {
                guna2ProgressBar1.Value += 2;
            }
            else
            {
                progressTimer.Stop();

                while (animatedIndex < animatedText.Length)
                    await Task.Delay(50);

                await ContinueAfterSplashAsync();
            }
        }

        private async Task ContinueAfterSplashAsync()
        {
            if (!userInfo.AutoLogin)
            {
                Hide();
                new LoginForm().Show();
            }
            else
            {
                if (!string.IsNullOrEmpty(userInfo.Username) && !string.IsNullOrEmpty(userInfo.Password))
                {
                    AuthResponse? response = await Program.api.Login(userInfo.Username, userInfo.Password);
                    if (response != null && response.success)
                    {
                        new MainMenu().Show();
                        Hide();
                        Program.api.LoadFilters();
                        Program.api.LoadStats();
                        Program.api.LoadLableDatas();
                        return;
                    }
                }
                new LoginForm().Show();
                Hide();
            }
        }

        private void label1_Click(object sender, EventArgs e) { }

    }
}
