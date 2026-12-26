using System.Net;
using System.Net.Http;
using System.Windows;
using System.Windows.Controls;
using SoundCloudPort.Models;
using SoundCloudPort.Services;

namespace SoundCloudPort;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        UpdateProxyInputState();
    }

    private NetworkSettings ReadSettings()
    {
        var mode = NetworkModeBox.SelectedIndex switch
        {
            1 => NetworkMode.CustomProxy,
            2 => NetworkMode.SystemVpn,
            _ => NetworkMode.Direct
        };

        return new NetworkSettings
        {
            Mode = mode,
            ProxyAddress = ProxyAddressBox.Text.Trim()
        };
    }

    private void NetworkModeBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (IsInitialized)
            UpdateProxyInputState();
    }

    private void UpdateProxyInputState()
    {
        ProxyAddressBox.IsEnabled = NetworkModeBox.SelectedIndex == 1;
    }

    private async void TestConnection_Click(object sender, RoutedEventArgs e)
    {
        ConnectionStatus.Text = "Проверяем соединение…";
        try
        {
            using var client = NetworkClientFactory.Create(ReadSettings());
            using var response = await client.GetAsync("https://api.soundcloud.com/");
            ConnectionStatus.Text = $"Сервер ответил: HTTP {(int)response.StatusCode} ({response.StatusCode}). Сетевой маршрут работает.";
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or InvalidOperationException or WebException)
        {
            ConnectionStatus.Text = $"Не удалось подключиться: {ex.Message}";
        }
    }

    private void Login_Click(object sender, RoutedEventArgs e)
    {
        MessageBox.Show(
            "Авторизация SoundCloud будет добавлена следующим этапом через OAuth 2.1 с PKCE. Для неё потребуются официальные API credentials.",
            "Авторизация пока не подключена",
            MessageBoxButton.OK,
            MessageBoxImage.Information);
    }
}
