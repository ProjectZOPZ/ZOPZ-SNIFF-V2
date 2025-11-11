using System;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using PacketDotNet;
using SharpPcap;

namespace ZOPZSNIFF_WPF.Services
{
    public class PacketCapturedEventArgs : EventArgs
    {
        public DateTime Timestamp { get; init; }
        public string Source { get; init; } = string.Empty;
        public string Destination { get; init; } = string.Empty;
        public string Protocol { get; init; } = string.Empty;
        public int Length { get; init; }
        public string Detail { get; init; } = string.Empty;
    }

    public class CaptureService
    {
        private ICaptureDevice? device;
        private CancellationTokenSource? cts;

        public event EventHandler<PacketCapturedEventArgs>? PacketCaptured;
        public bool IsRunning { get; private set; }

        public ICaptureDevice[] GetAllDevices()
        {
            return CaptureDeviceList.Instance.ToArray();
        }

        public async Task StartAsync(ICaptureDevice captureDevice, string filter, bool promiscuous, CancellationToken cancellationToken)
        {
            if (IsRunning) return;
            device = captureDevice;
            cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);

            await Task.Run(() =>
            {
                device.OnPacketArrival += OnPacketArrival;
                int readTimeoutMilliseconds = 1000;
                var mode = promiscuous ? DeviceModes.Promiscuous : DeviceModes.None;
                device.Open(mode, readTimeoutMilliseconds);
                if (!string.IsNullOrWhiteSpace(filter))
                {
                    device.Filter = filter;
                }
                IsRunning = true;
                device.StartCapture();
                try
                {
                    while (!cts.IsCancellationRequested)
                    {
                        Thread.Sleep(100);
                    }
                }
                finally
                {
                    try { device.StopCapture(); } catch { /* ignore */ }
                    try { device.Close(); } catch { /* ignore */ }
                    device.OnPacketArrival -= OnPacketArrival;
                    IsRunning = false;
                }
            }, cts.Token);
        }

        public void Stop()
        {
            if (!IsRunning) return;
            cts?.Cancel();
        }

        private void OnPacketArrival(object sender, PacketCapture e)
        {
            try
            {
                var raw = e.GetPacket();
                var parsed = Packet.ParsePacket(raw.LinkLayerType, raw.Data);
                var ip = parsed.Extract<IPPacket>();
                var tcp = parsed.Extract<TcpPacket>();
                var udp = parsed.Extract<UdpPacket>();

                string src = ip?.SourceAddress?.ToString() ?? string.Empty;
                string dst = ip?.DestinationAddress?.ToString() ?? string.Empty;
                string proto = tcp != null ? "TCP" : udp != null ? "UDP" : parsed.GetType().Name;

                var detailBuilder = new StringBuilder();
                detailBuilder.AppendLine($"Timestamp: {raw.Timeval.Date}");
                detailBuilder.AppendLine($"LinkType: {raw.LinkLayerType}");
                detailBuilder.AppendLine($"Length: {raw.Data.Length}");
                detailBuilder.AppendLine($"Protocol: {proto}");
                if (ip != null)
                {
                    detailBuilder.AppendLine($"IP: {ip.SourceAddress} -> {ip.DestinationAddress}");
                }
                if (tcp != null)
                {
                    detailBuilder.AppendLine($"TCP: {tcp.SourcePort} -> {tcp.DestinationPort}");
                }
                if (udp != null)
                {
                    detailBuilder.AppendLine($"UDP: {udp.SourcePort} -> {udp.DestinationPort}");
                }

                PacketCaptured?.Invoke(this, new PacketCapturedEventArgs
                {
                    Timestamp = raw.Timeval.Date,
                    Source = src,
                    Destination = dst,
                    Protocol = proto,
                    Length = raw.Data.Length,
                    Detail = detailBuilder.ToString()
                });
            }
            catch
            {
                // ignore malformed packets
            }
        }
    }
}


