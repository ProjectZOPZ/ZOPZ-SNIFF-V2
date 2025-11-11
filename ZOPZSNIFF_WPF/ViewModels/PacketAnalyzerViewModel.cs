using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Windows;
using System.Windows.Input;
using PacketDotNet;
using ZOPZSNIFF_WPF.Helpers;

namespace ZOPZSNIFF_WPF.ViewModels
{
    public class PacketAnalyzerViewModel : BaseViewModel
    {
        private readonly List<Packet> _packets;
        private int _currentIndex = 0;
        private PacketTreeNode? _selectedNode;

        public ObservableCollection<PacketTreeNode> PacketTree { get; } = new();

        public PacketTreeNode? SelectedNode
        {
            get => _selectedNode;
            set { _selectedNode = value; OnPropertyChanged(); }
        }

        private string _hexContent = string.Empty;
        public string HexContent
        {
            get => _hexContent;
            set { _hexContent = value; OnPropertyChanged(); }
        }

        private string _parsedContent = string.Empty;
        public string ParsedContent
        {
            get => _parsedContent;
            set { _parsedContent = value; OnPropertyChanged(); }
        }

        public string PacketInfo { get; set; } = string.Empty;
        public string CurrentPacketInfo => $"Packet {_currentIndex + 1} of {_packets.Count}";

        public ICommand PreviousPacketCommand { get; }
        public ICommand NextPacketCommand { get; }
        public ICommand CopyToClipboardCommand { get; }

        public PacketAnalyzerViewModel(List<Packet> packets)
        {
            _packets = packets ?? new List<Packet>();
            PreviousPacketCommand = new RelayCommand(_ => PreviousPacket(), _ => _currentIndex > 0);
            NextPacketCommand = new RelayCommand(_ => NextPacket(), _ => _currentIndex < _packets.Count - 1);
            CopyToClipboardCommand = new RelayCommand(_ => CopyToClipboard());
            
            if (_packets.Count > 0)
            {
                RenderPacket();
            }
        }

        private void PreviousPacket()
        {
            if (_currentIndex > 0)
            {
                _currentIndex--;
                RenderPacket();
            }
        }

        private void NextPacket()
        {
            if (_currentIndex < _packets.Count - 1)
            {
                _currentIndex++;
                RenderPacket();
            }
        }

        private void RenderPacket()
        {
            if (_currentIndex >= _packets.Count) return;

            var packet = _packets[_currentIndex];
            PacketTree.Clear();

            // Generate hex dump
            var packetBytes = packet.Bytes;
            HexContent = FormatHexDump(packetBytes);

            // Generate parsed content
            var parsedSb = new StringBuilder();
            RenderParsedContent(packet, parsedSb);
            ParsedContent = parsedSb.ToString();

            var rootNode = new PacketTreeNode { Name = "Packet Information", Value = string.Empty };
            PacketTree.Add(rootNode);

            var ethPacket = packet.Extract<EthernetPacket>();
            if (ethPacket != null)
            {
                var ethNode = new PacketTreeNode { Name = "Ethernet Header", Value = string.Empty };
                ethNode.Children.Add(new PacketTreeNode { Name = "Source Hardware Address", Value = ethPacket.SourceHardwareAddress.ToString() });
                ethNode.Children.Add(new PacketTreeNode { Name = "Destination Hardware Address", Value = ethPacket.DestinationHardwareAddress.ToString() });
                rootNode.Children.Add(ethNode);
            }

            var ipHdr = packet.Extract<IPv4Packet>();
            if (ipHdr != null)
            {
                var ipNode = new PacketTreeNode { Name = "IP Header", Value = string.Empty };
                foreach (var prop in ipHdr.GetType().GetProperties())
                {
                    if (prop.Name.Equals("Color", StringComparison.OrdinalIgnoreCase)) continue;
                    try
                    {
                        var value = prop.GetValue(ipHdr);
                        ipNode.Children.Add(new PacketTreeNode { Name = prop.Name, Value = value?.ToString() ?? "N/A" });
                    }
                    catch
                    {
                        ipNode.Children.Add(new PacketTreeNode { Name = prop.Name, Value = "Unable to retrieve value" });
                    }
                }
                rootNode.Children.Add(ipNode);

                var tcpPacket = packet.Extract<TcpPacket>();
                var udpPacket = packet.Extract<UdpPacket>();

                if (tcpPacket != null)
                {
                    var tcpNode = new PacketTreeNode { Name = "TCP Packet", Value = string.Empty };
                    tcpNode.Children.Add(new PacketTreeNode { Name = "Protocol", Value = "Transmission Control Protocol" });
                    tcpNode.Children.Add(new PacketTreeNode { Name = "Destination Port", Value = tcpPacket.DestinationPort.ToString() });
                    tcpNode.Children.Add(new PacketTreeNode { Name = "Source Port", Value = tcpPacket.SourcePort.ToString() });
                    tcpNode.Children.Add(new PacketTreeNode { Name = "Acknowledgment", Value = tcpPacket.Acknowledgment.ToString() });
                    tcpNode.Children.Add(new PacketTreeNode { Name = "Checksum", Value = tcpPacket.Checksum.ToString() });
                    tcpNode.Children.Add(new PacketTreeNode { Name = "Flags", Value = tcpPacket.Flags.ToString() });
                    tcpNode.Children.Add(new PacketTreeNode { Name = "Valid TCP Checksum", Value = tcpPacket.ValidTcpChecksum.ToString() });
                    tcpNode.Children.Add(new PacketTreeNode { Name = "Urgent", Value = tcpPacket.Urgent.ToString() });

                    var ipDetailsNode = new PacketTreeNode { Name = "IP Packet", Value = string.Empty };
                    ipDetailsNode.Children.Add(new PacketTreeNode { Name = "Destination Address", Value = ipHdr.DestinationAddress.ToString() });
                    ipDetailsNode.Children.Add(new PacketTreeNode { Name = "Source Address", Value = ipHdr.SourceAddress.ToString() });
                    ipDetailsNode.Children.Add(new PacketTreeNode { Name = "IP Version", Value = ipHdr.Version.ToString() });
                    ipDetailsNode.Children.Add(new PacketTreeNode { Name = "Protocol", Value = ipHdr.Protocol.ToString() });
                    ipDetailsNode.Children.Add(new PacketTreeNode { Name = "Time To Live (TTL)", Value = ipHdr.TimeToLive.ToString() });
                    tcpNode.Children.Add(ipDetailsNode);

                    rootNode.Children.Add(tcpNode);
                }
                else if (udpPacket != null)
                {
                    var udpNode = new PacketTreeNode { Name = "UDP Packet", Value = string.Empty };
                    udpNode.Children.Add(new PacketTreeNode { Name = "Protocol", Value = "User Datagram Protocol" });
                    udpNode.Children.Add(new PacketTreeNode { Name = "Destination Port", Value = udpPacket.DestinationPort.ToString() });
                    udpNode.Children.Add(new PacketTreeNode { Name = "Source Port", Value = udpPacket.SourcePort.ToString() });
                    udpNode.Children.Add(new PacketTreeNode { Name = "Checksum", Value = udpPacket.Checksum.ToString() });
                    udpNode.Children.Add(new PacketTreeNode { Name = "Valid UDP Checksum", Value = udpPacket.ValidUdpChecksum.ToString() });

                    var ipDetailsNode = new PacketTreeNode { Name = "IP Packet", Value = string.Empty };
                    ipDetailsNode.Children.Add(new PacketTreeNode { Name = "Destination Address", Value = ipHdr.DestinationAddress.ToString() });
                    ipDetailsNode.Children.Add(new PacketTreeNode { Name = "Source Address", Value = ipHdr.SourceAddress.ToString() });
                    ipDetailsNode.Children.Add(new PacketTreeNode { Name = "IP Version", Value = ipHdr.Version.ToString() });
                    ipDetailsNode.Children.Add(new PacketTreeNode { Name = "Protocol", Value = ipHdr.Protocol.ToString() });
                    ipDetailsNode.Children.Add(new PacketTreeNode { Name = "Time To Live (TTL)", Value = ipHdr.TimeToLive.ToString() });
                    udpNode.Children.Add(ipDetailsNode);

                    rootNode.Children.Add(udpNode);
                }

                var dataNode = new PacketTreeNode { Name = "Data Payload", Value = string.Empty };
                byte[]? payloadData = udpPacket?.PayloadData ?? tcpPacket?.PayloadData;
                if (payloadData != null && payloadData.Length > 0)
                {
                    dataNode.Value = string.Join(" ", payloadData.Select(b => b.ToString("x2")));
                }
                else
                {
                    dataNode.Value = "N/A";
                }
                rootNode.Children.Add(dataNode);
            }

            OnPropertyChanged(nameof(CurrentPacketInfo));
        }

        private string FormatHexDump(byte[] data)
        {
            if (data == null || data.Length == 0) return string.Empty;

            var sb = new StringBuilder();
            sb.AppendLine($"Data: ******* Raw Hex Output - length={data.Length} bytes");
            sb.AppendLine("Data: Segment:\tBytes:\tAscii:");

            for (int i = 0; i < data.Length; i += 16)
            {
                int offset = i;
                int count = Math.Min(16, data.Length - i);
                
                // Offset
                sb.Append($"{offset:X4}\t");
                
                // Hex bytes
                for (int j = 0; j < 16; j++)
                {
                    if (j < count)
                        sb.Append($"{data[i + j]:X2} ");
                    else
                        sb.Append("   ");
                }
                
                sb.Append("\t");
                
                // ASCII
                for (int j = 0; j < count; j++)
                {
                    byte b = data[i + j];
                    sb.Append((b >= 32 && b < 127) ? (char)b : '.');
                }
                
                sb.AppendLine();
            }

            return sb.ToString();
        }

        private void RenderParsedContent(Packet packet, StringBuilder sb)
        {
            var ethPacket = packet.Extract<EthernetPacket>();
            if (ethPacket != null)
            {
                sb.AppendLine("[Eth]");
                sb.AppendLine($"  Source hardware address: {ethPacket.SourceHardwareAddress}");
                sb.AppendLine($"  Destination hardware address: {ethPacket.DestinationHardwareAddress}");
                sb.AppendLine($"  Host hardware address: {ethPacket.SourceHardwareAddress}");
                sb.AppendLine();
            }

            sb.AppendLine("[Packet]");
            sb.AppendLine($"  Packet Length: {packet.Bytes.Length}");
            sb.AppendLine($"  PayloadInitialized: True");
            sb.AppendLine();

            var ipHdr = packet.Extract<IPv4Packet>();
            if (ipHdr != null)
            {
                sb.AppendLine($"[Extracted Packet]");
                
                var tcpPacket = packet.Extract<TcpPacket>();
                var udpPacket = packet.Extract<UdpPacket>();
                
                if (tcpPacket != null)
                {
                    sb.AppendLine($"  Protocol: Transmission Control Protocol");
                    sb.AppendLine($"  Dest Port: {tcpPacket.DestinationPort}");
                    sb.AppendLine($"  Src Port: {tcpPacket.SourcePort}");
                    sb.AppendLine($"  Acknowledged: {tcpPacket.Acknowledgment}");
                    sb.AppendLine($"  Checksum: {tcpPacket.Checksum}");
                    sb.AppendLine($"  Flags: {tcpPacket.Flags}");
                    sb.AppendLine($"  ValidTcpChecksum: {tcpPacket.ValidTcpChecksum}");
                    sb.AppendLine($"  Urgent: {tcpPacket.Urgent}");
                }
                else if (udpPacket != null)
                {
                    sb.AppendLine($"  Protocol: User Datagram Protocol");
                    sb.AppendLine($"  Dest Port: {udpPacket.DestinationPort}");
                    sb.AppendLine($"  Src Port: {udpPacket.SourcePort}");
                    sb.AppendLine($"  Checksum: {udpPacket.Checksum}");
                    sb.AppendLine($"  ValidUdpChecksum: {udpPacket.ValidUdpChecksum}");
                }
                
                sb.AppendLine($"  Ipv4:{ipHdr.DestinationAddress}");
            }
        }

        private void CopyToClipboard()
        {
            Clipboard.SetText(HexContent);
            NotificationHelper.ShowNotification("Hex content copied to clipboard!", Views.NotificationType.Success);
        }

        private void AppendNodeText(PacketTreeNode node, StringBuilder sb, int level)
        {
            sb.AppendLine(new string(' ', level * 4) + (string.IsNullOrEmpty(node.Value) ? node.Name : $"{node.Name}: {node.Value}"));
            foreach (var child in node.Children)
            {
                AppendNodeText(child, sb, level + 1);
            }
        }
    }

    public class PacketTreeNode
    {
        public string Name { get; set; } = string.Empty;
        public string Value { get; set; } = string.Empty;
        public List<PacketTreeNode> Children { get; set; } = new();
    }
}

