using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using Microsoft.Win32;
using ZOPZSNIFF_WPF.Helpers;
using ZOPZSNIFF_WPF.Services;
using ZOPZSNIFF_WPF.Views;
using ZOPZ_SNIFF.Config;
using ZOPZ_SNIFF.Config.Configs;
using ZOPZ_SNIFF.Json.Sniffer;
using ZOPZ_SNIFF.Utils;
using System.Windows.Data;

namespace ZOPZSNIFF_WPF.ViewModels
{
    public class SettingsViewModel : BaseViewModel
    {
        private readonly UserInfo userInfo = Configuration.UserInfoConfig!;
        private readonly Sniffer sniffer = Configuration.SnifferConfig!;

        private string _labelSearchText = string.Empty;
        private string _portFilterText = string.Empty;
        private string _ispFilterText = string.Empty;
        private bool _autoLogin;
        private bool _showDiscordRPC;
        private string _backgroundImagePath = string.Empty;
        
        // Tab visibility properties
        private bool _showFilteredGamesTab = true;
        private bool _showOtherInfoTab = true;
        private bool _showXboxTab = true;
        private bool _showPlayStationTab = true;
        private bool _showToolTab = true;
        private bool _showArpSpoofingTab = true;
        private string _selectedLanguage = "en-US";

        public ObservableCollection<LabelItem> Labels { get; } = new();
        public ObservableCollection<FilterItem> GameFilters { get; } = new();
        public ObservableCollection<PortChipItem> BlockedPorts { get; } = new();
        public ObservableCollection<IspChipItem> BlockedISPs { get; } = new();

        public string Username => userInfo?.Username ?? "Unknown";
        public string LastLogin => DateTime.Now.ToString("MMM/dd/yyyy");
        public string AppVersion => UpdateService.GetCurrentVersion();
        public string? TotalClients => ZopzApiService.Api.statistics?.TotalUserCount.ToString();
        public string? TotalWithPlan => ZopzApiService.Api.statistics?.ProgramStatistics?.Zopzsniff?.UserCount.ToString();

        public string LabelSearchText
        {
            get => _labelSearchText;
            set
            {
                _labelSearchText = value;
                OnPropertyChanged();
                FilterLabels();
            }
        }

        public string PortFilterText
        {
            get => _portFilterText;
            set { _portFilterText = value; OnPropertyChanged(); }
        }

        public string ISPFilterText
        {
            get => _ispFilterText;
            set { _ispFilterText = value; OnPropertyChanged(); }
        }

        public bool AutoLogin
        {
            get => _autoLogin;
            set
            {
                _autoLogin = value;
                OnPropertyChanged();
                if (userInfo != null)
                {
                    userInfo.AutoLogin = value;
                    Configuration.SaveConfiguration(userInfo);
                }
            }
        }

        public bool ShowDiscordRPC
        {
            get => _showDiscordRPC;
            set
            {
                _showDiscordRPC = value;
                OnPropertyChanged();
                if (userInfo != null)
                {
                    userInfo.ShowDiscordRPC = value;
                    Configuration.SaveConfiguration(userInfo);
                }
                // Update Discord RPC immediately when setting changes
                ZopzApiService.Api.customRpc?.SetRPC(value);
                if (value)
                {
                    ZopzApiService.Api.customRpc?.UpdateRichPresence(string.Empty, "Status: Idle");
                }
            }
        }

        public bool ShowFilteredGamesTab
        {
            get => _showFilteredGamesTab;
            set
            {
                _showFilteredGamesTab = value;
                OnPropertyChanged();
                if (userInfo != null)
                {
                    userInfo.ShowFilteredGamesTab = value;
                    Configuration.SaveConfiguration(userInfo);
                }
            }
        }

        public bool ShowOtherInfoTab
        {
            get => _showOtherInfoTab;
            set
            {
                _showOtherInfoTab = value;
                OnPropertyChanged();
                if (userInfo != null)
                {
                    userInfo.ShowOtherInfoTab = value;
                    Configuration.SaveConfiguration(userInfo);
                }
            }
        }

        public bool ShowXboxTab
        {
            get => _showXboxTab;
            set
            {
                _showXboxTab = value;
                OnPropertyChanged();
                if (userInfo != null)
                {
                    userInfo.ShowXboxTab = value;
                    Configuration.SaveConfiguration(userInfo);
                }
            }
        }

        public bool ShowPlayStationTab
        {
            get => _showPlayStationTab;
            set
            {
                _showPlayStationTab = value;
                OnPropertyChanged();
                if (userInfo != null)
                {
                    userInfo.ShowPlayStationTab = value;
                    Configuration.SaveConfiguration(userInfo);
                }
            }
        }

        public bool ShowToolTab
        {
            get => _showToolTab;
            set
            {
                _showToolTab = value;
                OnPropertyChanged();
                if (userInfo != null)
                {
                    userInfo.ShowToolTab = value;
                    Configuration.SaveConfiguration(userInfo);
                }
            }
        }

        public bool ShowArpSpoofingTab
        {
            get => _showArpSpoofingTab;
            set
            {
                _showArpSpoofingTab = value;
                OnPropertyChanged();
                if (userInfo != null)
                {
                    userInfo.ShowArpSpoofingTab = value;
                    Configuration.SaveConfiguration(userInfo);
                }
            }
        }

        public ICommand AddLabelCommand { get; }
        public ICommand AddPortCommand { get; }
        public ICommand AddISPCommand { get; }
        public ICommand CopyLabelCommand { get; }
        public ICommand DeleteLabelCommand { get; }
        public ICommand ClearLabelsCommand { get; }
        public ICommand CloseCommand { get; }

        public ObservableCollection<LanguageInfo> AvailableLanguages { get; } = new();

        public string SelectedLanguage
        {
            get => _selectedLanguage;
            set
            {
                _selectedLanguage = value;
                OnPropertyChanged();
                if (userInfo != null)
                {
                    userInfo.Language = value;
                    Configuration.SaveConfiguration(userInfo);
                }
                LocalizationHelper.Instance.CurrentLanguage = value;
            }
        }
        public ICommand ToggleFilterCommand { get; }
        public ICommand RemovePortCommand { get; }
        public ICommand RemoveISPCommand { get; }
        public ICommand SelectBackgroundImageCommand { get; }
        public ICommand ClearBackgroundImageCommand { get; }

        public SettingsViewModel()
        {
            AddLabelCommand = new RelayCommand(_ => AddLabel());
            AddPortCommand = new RelayCommand(_ => AddPort());
            AddISPCommand = new RelayCommand(_ => AddISP());
            CopyLabelCommand = new RelayCommand(parameter => CopyLabel(parameter));
            DeleteLabelCommand = new RelayCommand(parameter => DeleteLabel(parameter));
            ClearLabelsCommand = new RelayCommand(_ => ClearLabels());
            CloseCommand = new RelayCommand(_ => Close());
            ToggleFilterCommand = new RelayCommand(parameter => ToggleFilter(parameter?.ToString() ?? string.Empty));
            RemovePortCommand = new RelayCommand(parameter => { if (parameter is ushort port) RemovePort(port); });
            RemoveISPCommand = new RelayCommand(parameter => { if (parameter is string isp) RemoveISP(isp); });
            SelectBackgroundImageCommand = new RelayCommand(_ => SelectBackgroundImage());
            ClearBackgroundImageCommand = new RelayCommand(_ => ClearBackgroundImage());

            // Load available languages
            foreach (var lang in LocalizationHelper.GetAvailableLanguages())
            {
                AvailableLanguages.Add(lang);
            }

            LoadData();
        }

        private void LoadData()
        {
            FilterManager.Load();
            ZopzApiService.Api.LoadLableDatas();
            LoadLabels();
            LoadGameFilters();
            LoadBlockedPorts();
            LoadBlockedISPs();

            if (userInfo != null)
            {
                AutoLogin = userInfo.AutoLogin;
                ShowDiscordRPC = userInfo.ShowDiscordRPC;
                ShowFilteredGamesTab = userInfo.ShowFilteredGamesTab;
                ShowOtherInfoTab = userInfo.ShowOtherInfoTab;
                ShowXboxTab = userInfo.ShowXboxTab;
                ShowPlayStationTab = userInfo.ShowPlayStationTab;
                ShowToolTab = userInfo.ShowToolTab;
                ShowArpSpoofingTab = userInfo.ShowArpSpoofingTab;
                
                // Load language setting
                if (!string.IsNullOrEmpty(userInfo.Language))
                {
                    SelectedLanguage = userInfo.Language;
                    LocalizationHelper.Instance.CurrentLanguage = userInfo.Language;
                }
            }

            // Load background image path from settings
            var settingsPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "settings", "background.txt");
            if (File.Exists(settingsPath))
            {
                BackgroundImagePath = File.ReadAllText(settingsPath).Trim();
            }
        }

        private void LoadLabels()
        {
            Labels.Clear();
            if (ZopzApiService.Api.Labels != null)
            {
                for (int i = 0; i < ZopzApiService.Api.Labels.Count; i++)
                {
                    var label = ZopzApiService.Api.Labels[i];
                    Labels.Add(new LabelItem
                    {
                        Id = i + 1,
                        Name = label.Name ?? string.Empty,
                        IPAddress = label.Value ?? string.Empty
                    });
                }
            }
        }

        private void LoadGameFilters()
        {
            GameFilters.Clear();
            var filters = ZopzApiService.Api.Filters?.OrderByDescending(x => x.Name);
            if (filters != null)
            {
                foreach (var filter in filters)
                {
                    GameFilters.Add(new FilterItem
                    {
                        Name = filter.Name ?? string.Empty,
                        Type = filter.Type ?? string.Empty,
                        Platform = filter.Platform ?? string.Empty,
                        IsEnabled = sniffer?.EnabledFilters?.Contains(filter.Name ?? string.Empty) ?? false
                    });
                }
            }
        }

        private void LoadBlockedPorts()
        {
            BlockedPorts.Clear();
            foreach (var port in FilterManager.BlockedPorts)
            {
                BlockedPorts.Add(new PortChipItem { Port = port });
            }
        }

        private void LoadBlockedISPs()
        {
            BlockedISPs.Clear();
            foreach (var isp in FilterManager.BlockedISPs)
            {
                BlockedISPs.Add(new IspChipItem { ISP = isp });
            }
        }


        private void FilterLabels()
        {
            if (string.IsNullOrWhiteSpace(LabelSearchText))
            {
                LoadLabels();
                return;
            }

            var filtered = ZopzApiService.Api.Labels?
                .Where(l => l.Name?.ToLower().Contains(LabelSearchText.ToLower()) == true)
                .ToList();

            Labels.Clear();
            if (filtered != null)
            {
                for (int i = 0; i < filtered.Count; i++)
                {
                    var label = filtered[i];
                    Labels.Add(new LabelItem
                    {
                        Id = i + 1,
                        Name = label.Name ?? string.Empty,
                        IPAddress = label.Value ?? string.Empty
                    });
                }
            }
        }

        private void AddLabel()
        {
            var settingsWindow = Application.Current.Windows.OfType<Views.SettingsView>().FirstOrDefault();
            var dialog = new Views.Dialogs.AddLabelDialog
            {
                Owner = settingsWindow ?? Application.Current.MainWindow
            };
            if (dialog.ShowDialog() == true)
            {
                var label = new LabelData
                {
                    Name = dialog.LabelName,
                    Value = dialog.IPAddress
                };

                ZopzApiService.Api.CreateLableData(label);
                ZopzApiService.Api.Labels?.Add(label);
                Application.Current.Dispatcher.Invoke(() => LoadLabels());
            }
        }


        private void AddPort()
        {
            if (ushort.TryParse(PortFilterText.Trim(), out ushort port))
            {
                FilterManager.AddPort(port);
                LoadBlockedPorts();
                PortFilterText = string.Empty;
            }
        }

        private void AddISP()
        {
            string isp = ISPFilterText.Trim().ToLower();
            if (!string.IsNullOrEmpty(isp))
            {
                FilterManager.AddISP(isp);
                LoadBlockedISPs();
                ISPFilterText = string.Empty;
            }
        }

        private void CopyLabel(object? parameter)
        {
            if (parameter is LabelItem label)
            {
                Clipboard.SetText($"{label.Name} {label.IPAddress}");
            }
        }

        private void DeleteLabel(object? parameter)
        {
            if (parameter is LabelItem label)
            {
                var labelData = ZopzApiService.Api.Labels?.FirstOrDefault(l => l.Name == label.Name && l.Value == label.IPAddress);
                if (labelData != null)
                {
                    ZopzApiService.Api.Labels?.Remove(labelData);
                    LoadLabels();
                }
            }
        }

        private void ClearLabels()
        {
            Labels.Clear();
            NotificationHelper.ShowNotification("Rows Have Been Cleared", NotificationType.Info);
        }

        private void Close()
        {
            // Window close handled by view
        }

        public void ToggleFilter(string filterName)
        {
            if (sniffer?.EnabledFilters == null) return;

            if (sniffer.EnabledFilters.Contains(filterName))
            {
                sniffer.EnabledFilters.Remove(filterName);
            }
            else
            {
                sniffer.EnabledFilters.Add(filterName);
            }

            Configuration.SaveConfiguration(sniffer);
            LoadGameFilters();
        }

        public void RemovePort(ushort port)
        {
            FilterManager.RemovePort(port);
            LoadBlockedPorts();
        }

        public void RemoveISP(string isp)
        {
            FilterManager.RemoveISP(isp);
            LoadBlockedISPs();
        }

        public string BackgroundImagePath
        {
            get => _backgroundImagePath;
            set
            {
                _backgroundImagePath = value;
                OnPropertyChanged();
                SaveBackgroundImagePath();
            }
        }

        private void SelectBackgroundImage()
        {
            var openFileDialog = new OpenFileDialog
            {
                Filter = "Image Files (*.png;*.jpg;*.jpeg;*.bmp;*.gif)|*.png;*.jpg;*.jpeg;*.bmp;*.gif|All Files (*.*)|*.*",
                Title = "Select Background Image"
            };

            if (openFileDialog.ShowDialog() == true)
            {
                BackgroundImagePath = openFileDialog.FileName;
                NotificationHelper.ShowNotification("Background image selected successfully", NotificationType.Success);
            }
        }

        private void ClearBackgroundImage()
        {
            BackgroundImagePath = string.Empty;
            NotificationHelper.ShowNotification("Background image cleared", NotificationType.Info);
        }

        private void SaveBackgroundImagePath()
        {
            try
            {
                var settingsDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "settings");
                if (!Directory.Exists(settingsDir))
                {
                    Directory.CreateDirectory(settingsDir);
                }

                var settingsPath = Path.Combine(settingsDir, "background.txt");
                File.WriteAllText(settingsPath, BackgroundImagePath);
            }
            catch (Exception ex)
            {
                NotificationHelper.ShowNotification($"Failed to save background image setting: {ex.Message}", NotificationType.Error);
            }
        }
    }

    public class LabelItem
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string IPAddress { get; set; } = string.Empty;
    }

    public class FilterItem
    {
        public string Name { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public string Platform { get; set; } = string.Empty;
        public bool IsEnabled { get; set; }
    }

    public class PortChipItem
    {
        public ushort Port { get; set; }
    }

    public class IspChipItem
    {
        public string ISP { get; set; } = string.Empty;
    }

}
