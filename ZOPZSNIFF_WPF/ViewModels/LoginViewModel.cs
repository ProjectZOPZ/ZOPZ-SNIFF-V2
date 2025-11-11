using System;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using ZOPZSNIFF_WPF.Helpers;
using ZOPZSNIFF_WPF.Services;
using ZOPZSNIFF_WPF.Views;
using ZOPZ_SNIFF.Config;
using ZOPZ_SNIFF.Config.Configs;
using ZOPZ_SNIFF.Json.Auth;

namespace ZOPZSNIFF_WPF.ViewModels
{
    public class LoginViewModel : BaseViewModel
    {
        private string username = string.Empty;
        private string password = string.Empty;
        private bool rememberMe = false;
        private bool isLoggingIn = false;
        private string loginButtonText = "Login";

        public string Username
        {
            get => username;
            set { username = value; OnPropertyChanged(); }
        }

        public string Password
        {
            get => password;
            set { password = value; OnPropertyChanged(); }
        }

        public bool RememberMe
        {
            get => rememberMe;
            set { rememberMe = value; OnPropertyChanged(); SaveRememberMe(); }
        }

        public bool IsLoggingIn
        {
            get => isLoggingIn;
            set { isLoggingIn = value; OnPropertyChanged(); }
        }

        public string LoginButtonText
        {
            get => loginButtonText;
            set { loginButtonText = value; OnPropertyChanged(); }
        }

        public ICommand LoginCommand { get; }
        public event Action? LoginSuccessful;

        public LoginViewModel()
        {
            LoginCommand = new RelayCommand(async _ => await LoginAsync(), _ => !IsLoggingIn && !string.IsNullOrWhiteSpace(Username) && !string.IsNullOrWhiteSpace(Password));
            LoadSavedCredentials();
        }

        private void LoadSavedCredentials()
        {
            var userInfo = Configuration.UserInfoConfig;
            if (userInfo != null && userInfo.RememberMe)
            {
                Username = userInfo.Username ?? string.Empty;
                Password = userInfo.Password ?? string.Empty;
                RememberMe = userInfo.RememberMe;
            }
        }

        private void SaveRememberMe()
        {
            var userInfo = Configuration.UserInfoConfig;
            if (userInfo != null)
            {
                userInfo.RememberMe = RememberMe;
                Configuration.SaveConfiguration(userInfo);
            }
        }

        private async Task LoginAsync()
        {
            if (IsLoggingIn) return;

            IsLoggingIn = true;
            LoginButtonText = "Signing you in...";

            try
            {
                AuthResponse? response = await ZopzApiService.Api.Login(Username, Password);

                if (response != null && response.success)
                {
                    var userInfo = Configuration.UserInfoConfig;
                    if (userInfo != null)
                    {
                        userInfo.Username = Username;
                        userInfo.Password = Password;
                        userInfo.AutoLogin = true;
                        Configuration.SaveConfiguration(userInfo);
                    }

                    ZopzApiService.Api.LoadFilters();
                    ZopzApiService.Api.LoadStats();
                    ZopzApiService.Api.LoadLableDatas();

                    NotificationHelper.ShowNotification($"Welcome back {Username}", NotificationType.Success);
                    LoginSuccessful?.Invoke();
                }
                else
                {
                    LoginButtonText = "Login";
                    string errorMsg = response?.message ?? "Login failed. Please try again.";
                    NotificationHelper.ShowNotification(errorMsg, NotificationType.Error);
                    Password = string.Empty;
                }
            }
            catch (Exception ex)
            {
                LoginButtonText = "Login";
                NotificationHelper.ShowNotification($"Error: {ex.Message}", NotificationType.Error);
                Password = string.Empty;
            }
            finally
            {
                IsLoggingIn = false;
            }
        }
    }
}

