using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Input;
using PacketDotNet;
using SharpPcap;
using ZOPZSNIFF_WPF.Helpers;
using ZOPZSNIFF_WPF.Models;
using ZOPZSNIFF_WPF.Services;
using ZOPZSNIFF_WPF.Stores;
using ZOPZ_SNIFF.Api;
using ZOPZ_SNIFF.Config;

namespace ZOPZSNIFF_WPF.ViewModels
{
    public class MainViewModel : BaseViewModel
    {
        private readonly CaptureService captureService;
        private readonly NavigationStore navigationStore = new NavigationStore();
        private ICaptureDevice? selectedDevice;
        private string filter = string.Empty;
        private bool promiscuous = true;
        private PacketItem? selectedPacket;
        private string selectedPacketDetail = string.Empty;
        private readonly Dictionary<string, IpSummaryItem> ipToSummary = new();
        private readonly ZOPZ_SNIFF.Auth.ZopzApi zopzApi = new ZOPZ_SNIFF.Auth.ZopzApi();

        public ObservableCollection<ICaptureDevice> Devices { get; } = new();
        public ObservableCollection<PacketItem> Packets { get; } = new();
        public ObservableCollection<IpSummaryItem> IpSummaries { get; } = new();

        public ICaptureDevice? SelectedDevice
        {
            get => selectedDevice;
            set { selectedDevice = value; OnPropertyChanged(); }
        }

        public string Filter
        {
            get => filter;
            set { filter = value; OnPropertyChanged(); }
        }

        public bool Promiscuous
        {
            get => promiscuous;
            set { promiscuous = value; OnPropertyChanged(); }
        }

        public PacketItem? SelectedPacket
        {
            get => selectedPacket;
            set
            {
                selectedPacket = value;
                OnPropertyChanged();
                SelectedPacketDetail = selectedPacket?.RawDetail ?? string.Empty;
            }
        }

        public string SelectedPacketDetail
        {
            get => selectedPacketDetail;
            set { selectedPacketDetail = value; OnPropertyChanged(); }
        }

        public ICommand StartCaptureCommand { get; }
        public ICommand StopCaptureCommand { get; }
        public ICommand ToggleDrawerCommand { get; }
        public ICommand NavigateCaptureCommand { get; }
        public ICommand NavigatePacketsCommand { get; }
        public ICommand NavigateSettingsCommand { get; }

        private BaseViewModel? currentViewModel;
        public BaseViewModel? CurrentViewModel
        {
            get => currentViewModel;
            set { currentViewModel = value; OnPropertyChanged(); }
        }

        public MainViewModel()
        {
            captureService = new CaptureService();
            captureService.PacketCaptured += OnPacketCaptured;

            StartCaptureCommand = new RelayCommand(async _ => await StartAsync(), _ => SelectedDevice != null);
            StopCaptureCommand = new RelayCommand(_ => captureService.Stop(), _ => captureService.IsRunning);
            ToggleDrawerCommand = new RelayCommand(_ => { /* wired in XAML host if needed */ });
            NavigateCaptureCommand = new RelayCommand(_ => CurrentViewModel = this);
            NavigatePacketsCommand = new RelayCommand(_ => CurrentViewModel = this);
            NavigateSettingsCommand = new RelayCommand(_ => CurrentViewModel = new SettingsViewModel());

            LoadDevices();
            CurrentViewModel = this;
            Configuration.LoadConfigurations();
        }

        private void LoadDevices()
        {
            Devices.Clear();
            foreach (var dev in captureService.GetAllDevices())
            {
                Devices.Add(dev);
            }
            SelectedDevice = Devices.FirstOrDefault();
        }

        private async Task StartAsync()
        {
            Packets.Clear();
            SelectedPacket = null;
            SelectedPacketDetail = string.Empty;
            if (SelectedDevice == null) return;
            await captureService.StartAsync(SelectedDevice, Filter, Promiscuous, CancellationToken.None);
        }

        private void OnPacketCaptured(object? sender, PacketCapturedEventArgs e)
        {
            var item = new PacketItem
            {
                Timestamp = e.Timestamp,
                Source = e.Source,
                Destination = e.Destination,
                Protocol = e.Protocol,
                Length = e.Length,
                RawDetail = e.Detail
            };

            // choose an IP to aggregate on (prefer non-empty source)
            string ip = !string.IsNullOrWhiteSpace(e.Source) ? e.Source : e.Destination;
            if (string.IsNullOrWhiteSpace(ip)) return;

            IpSummaryItem summary;
            bool isNew;
            lock (ipToSummary)
            {
                isNew = !ipToSummary.TryGetValue(ip, out summary!);
                if (isNew)
                {
                    summary = new IpSummaryItem { IPAddress = ip, Label = zopzApi.LookupUsername(ip) ?? string.Empty, Packets = 0 };
                    ipToSummary[ip] = summary;
                }
                summary.Packets += 1;
            }

            App.Current.Dispatcher.Invoke(() =>
            {
                Packets.Add(item);
                if (isNew) IpSummaries.Add(summary);
                // Force UI refresh for packet count changes
                var idx = IpSummaries.IndexOf(summary);
                if (idx >= 0)
                {
                    var temp = IpSummaries[idx];
                    IpSummaries[idx] = temp;
                }
            });

            if (isNew)
            {
                _ = Task.Run(async () =>
                {
                    try
                    {
                        var geo = await Info.GetAddressInfo(ip);
                        if (geo != null)
                        {
                            summary.Country = geo.Country;
                            summary.State = geo.Region;
                            summary.City = geo.City;
                            summary.ISP = geo.Isp;
                            App.Current.Dispatcher.Invoke(() =>
                            {
                                var idx = IpSummaries.IndexOf(summary);
                                if (idx >= 0)
                                {
                                    var temp = IpSummaries[idx];
                                    IpSummaries[idx] = temp;
                                }
                            });
                        }
                    }
                    catch { }
                });
            }
        }

        private new void OnPropertyChanged([CallerMemberName] string? name = null) => base.OnPropertyChanged(name);
    }
}


