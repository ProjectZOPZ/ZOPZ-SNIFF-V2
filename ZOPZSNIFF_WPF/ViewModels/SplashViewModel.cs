using System;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Animation;
using ZOPZ_SNIFF.Config;
using ZOPZ_SNIFF.Config.Configs;
using ZOPZ_SNIFF.Json.Auth;
using ZOPZSNIFF_WPF.Services;

namespace ZOPZSNIFF_WPF.ViewModels
{
    public class SplashViewModel : BaseViewModel
    {
        private string animatedText = "ZOPZ SNIFF";
        private int animatedIndex = 0;
        private int progressValue = 0;
        private string displayText = string.Empty;

        public string DisplayText
        {
            get => displayText;
            set { displayText = value; OnPropertyChanged(); }
        }

        public int ProgressValue
        {
            get => progressValue;
            set { progressValue = value; OnPropertyChanged(); }
        }

        public event Action? SplashComplete;

        private readonly UserInfo userInfo = Configuration.UserInfoConfig!;
        private System.Windows.Threading.DispatcherTimer? textTimer;
        private System.Windows.Threading.DispatcherTimer? progressTimer;

        public SplashViewModel()
        {
            StartAnimations();
        }

        private void StartAnimations()
        {
            // Text animation timer - slower for better performance
            textTimer = new System.Windows.Threading.DispatcherTimer
            {
                Interval = TimeSpan.FromMilliseconds(150)
            };
            textTimer.Tick += TextTimer_Tick;
            textTimer.Start();

            // Progress bar timer - slower for better performance
            progressTimer = new System.Windows.Threading.DispatcherTimer
            {
                Interval = TimeSpan.FromMilliseconds(50)
            };
            progressTimer.Tick += ProgressTimer_Tick;
            progressTimer.Start();
        }

        private void TextTimer_Tick(object? sender, EventArgs e)
        {
            if (animatedIndex < animatedText.Length)
            {
                DisplayText += animatedText[animatedIndex];
                animatedIndex++;
            }
            else
            {
                textTimer?.Stop();
            }
        }

        private async void ProgressTimer_Tick(object? sender, EventArgs e)
        {
            if (ProgressValue < 100)
            {
                ProgressValue += 2;
            }
            else
            {
                progressTimer?.Stop();

                // Wait for text animation to complete
                while (animatedIndex < animatedText.Length)
                    await Task.Delay(50);

                await ContinueAfterSplashAsync();
            }
        }

        private async Task ContinueAfterSplashAsync()
        {
            // Fade out
            await Task.Delay(300);

            if (!userInfo.AutoLogin)
            {
                SplashComplete?.Invoke();
            }
            else
            {
                if (!string.IsNullOrEmpty(userInfo.Username) && !string.IsNullOrEmpty(userInfo.Password))
                {
                    AuthResponse? response = await ZopzApiService.Api.Login(userInfo.Username, userInfo.Password);
                    if (response != null && response.success)
                    {
                        ZopzApiService.Api.LoadFilters();
                        ZopzApiService.Api.LoadStats();
                        ZopzApiService.Api.LoadLableDatas();
                        SplashComplete?.Invoke();
                        return;
                    }
                }
                SplashComplete?.Invoke();
            }
        }

        public void Cleanup()
        {
            textTimer?.Stop();
            progressTimer?.Stop();
        }
    }
}

