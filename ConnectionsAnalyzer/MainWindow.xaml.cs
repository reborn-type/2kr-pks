using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using ConnectionsAnalyzer.Models;
using System.Net.NetworkInformation;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;

namespace ConnectionsAnalyzer
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            LoadInterfaces();
        }

        private void LoadInterfaces() 
        {
            var interfaceModels = new List<NetworkModel>();

            foreach (NetworkInterface ni in NetworkInterface.GetAllNetworkInterfaces())
            {
                var ipProps = ni.GetIPProperties();
                var ipv4 = ipProps.UnicastAddresses.FirstOrDefault(a => a.Address.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork);

                interfaceModels.Add(new NetworkModel
                {
                    Name = ni.Name,
                    Description = ni.Description,
                    Status = ni.OperationalStatus.ToString(),
                    Type = ni.NetworkInterfaceType.ToString(),
                    Speed = ni.Speed != -1 ? $"{(ni.Speed / 1_000_000.0)} Mbps" : "Unknown",
                    MacAddress = ni.GetPhysicalAddress().ToString(),
                    IpAddress = ipv4?.Address.ToString() ?? "N/A",
                    SubnetMask = ipv4?.IPv4Mask.ToString() ?? "N/A"
                });
            }
            InterfaceList.ItemsSource = interfaceModels; 
        }

        private void RefreshInterfaces_Click(object sender, RoutedEventArgs e) => LoadInterfaces();

        private void InterfaceList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (InterfaceList.SelectedItem is NetworkModel model)
            {
                DetailsText.Text = $"Описание: {model.Description}\n" +
                                    $"Тип: {model.Type}\n" +
                                    $"Статус: {model.Status}\n" +
                                    $"Скорость: {model.Speed}\n" +
                                    $"IP: {model.IpAddress}\n" +
                                    $"Маска: {model.SubnetMask}\n" +
                                    $"MAC: {model.MacAddress}\n";
            }
        }

        private async void AnalyzeUrl_Click(object sender, RoutedEventArgs e)
        {
            string urlText = UrlInput.Text.Trim();
            if (string.IsNullOrEmpty(urlText)) return;
            try
            {
                if (!urlText.Contains("://")) urlText = "http://" + urlText;

                Uri uri = new Uri(urlText);
                string results = $"Компоненты URL:\n" +
                                    $"Схема: {uri.Scheme}\n" +
                                    $"Хост: {uri.Host}\n" +
                                    $"Порт: {uri.Port}\n" +
                                    $"Путь: {uri.AbsolutePath}\n" +
                                    $"Запрос: {uri.Query}\n" +
                                    $"Фрагмент: {uri.Fragment}\n\n";

                results += "DNS информация:\n";
                var hostEntry = await Dns.GetHostEntryAsync(uri.Host); 
                foreach( var addr in hostEntry.AddressList)
                {
                    results += $"IP: {addr} [{GetAddressType(addr)}]\n";
                }

                results += $"\nPing проверка:\n";
                Ping ping = new Ping();
                PingReply reply = await ping.SendPingAsync(uri.Host, 2000);
                results += $"Статус: {reply.Status}\n" +
                            $"Время: {(reply.Status == IPStatus.Success ? reply.RoundtripTime + "ms" : "N/A")}\n";

                UrlResults.Text = results;

                if (!HistoryCombo.Items.Contains(urlText)) HistoryCombo.Items.Add(urlText);
            } 
            catch (Exception ex){
                MessageBox.Show($"Ошибка: {ex.Message}", "Анализ прерван", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private string GetAddressType(IPAddress address)
        {
            if (IPAddress.IsLoopback(address)) return "Loopback";

            byte[] bytes = address.GetAddressBytes();
            if (address.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork)
            {
                if (bytes[0] == 192 && bytes[1] == 168) return "Локальный [Private]";
                if (bytes[0] == 10) return "Локальный [Private]";
                if (bytes[0] == 172 && (bytes[1] >= 16 && bytes[1] <= 31)) return "Локальный [Private]";
                return "Публичный [Public]";
            }
            return "IPv6/Other";
        }

        private void HistoryCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (HistoryCombo.SelectedItem != null) UrlInput.Text = HistoryCombo.SelectedItem.ToString();
        }
    }
}