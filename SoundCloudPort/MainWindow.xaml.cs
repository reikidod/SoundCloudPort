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
        var settings = AppSettingsStore.Load();
        NetworkModeBox.SelectedIndex = settings.Mode switch
        {
            NetworkMode.CustomProxy => 1,
            NetworkMode.SystemVpn => 2,
            _ => 0
        };
        ProxyAddressBox.Text = settings.ProxyAddress;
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

    protected override void OnClosed(EventArgs e)
    {
        try
        {
            AppSettingsStore.Save(ReadSettings());
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            MessageBox.Show(
                $"Не удалось сохранить сетевые настройки: {ex.Message}",
                "SoundCloudPort",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);
        }

        base.OnClosed(e);
    }

    private async void TestConnection_Click(object sender, RoutedEventArgs e)
    {
        TestConnectionButton.IsEnabled = false;
        ConnectionStatus.Text = "Проверяем соединение…";
        try
        {
            using var client = NetworkClientFactory.Create(ReadSettings());
            using var response = await client.GetAsync("https://api.soundcloud.com/");
            ConnectionStatus.Text =
                $"Сервер ответил: HTTP {(int)response.StatusCode} ({response.StatusCode}). Сетевой маршрут работает.";
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or InvalidOperationException or WebException or IOException)
        {
            ConnectionStatus.Text = $"Не удалось подключиться: {ex.Message}";
        }
        finally
        {
            TestConnectionButton.IsEnabled = true;
        }
    }

    private void Login_Click(object sender, RoutedEventArgs e)
    {
        MessageBox.Show(
            "Авторизация будет подключена через официальный OAuth 2.1 с PKCE. Для этого нужны Client ID и Redirect URI зарегистрированного приложения SoundCloud. Не вводи пароль SoundCloud в сторонние формы.",
            "Требуются API credentials",
            MessageBoxButton.OK,
            MessageBoxImage.Information);
    }
}
