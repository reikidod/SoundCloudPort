using System.Diagnostics;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Microsoft.Web.WebView2.Core;
using SoundCloudPort.Models;
using SoundCloudPort.Services;

namespace SoundCloudPort;

public partial class MainWindow : Window
{
    private const string SoundCloudHome = "https://soundcloud.com/";
    private bool _browserInitialized;
    private bool _browserInitializationInProgress;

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
        Loaded += MainWindow_Loaded;
    }

    private async void MainWindow_Loaded(object sender, RoutedEventArgs e) => await InitializeBrowserAsync();

    private NetworkSettings ReadSettings()
    {
        var mode = NetworkModeBox.SelectedIndex switch
        {
            1 => NetworkMode.CustomProxy,
            2 => NetworkMode.SystemVpn,
            _ => NetworkMode.Direct
        };
        return new NetworkSettings { Mode = mode, ProxyAddress = ProxyAddressBox.Text.Trim() };
    }

    private void NetworkModeBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (IsInitialized) UpdateProxyInputState();
    }

    private void UpdateProxyInputState() => ProxyAddressBox.IsEnabled = NetworkModeBox.SelectedIndex == 1;

    private async Task InitializeBrowserAsync()
    {
        if (_browserInitialized || _browserInitializationInProgress) return;
        _browserInitializationInProgress = true;
        BrowserOverlay.Visibility = Visibility.Visible;
        RetryBrowserButton.Visibility = Visibility.Collapsed;
        BrowserStatusText.Text = "Инициализация WebView2 и сетевого маршрута…";

        try
        {
            var userDataFolder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "SoundCloudPort", "WebView2");
            Directory.CreateDirectory(userDataFolder);
            var options = new CoreWebView2EnvironmentOptions { AdditionalBrowserArguments = BuildBrowserArguments(ReadSettings()) };
            var environment = await CoreWebView2Environment.CreateAsync(null, userDataFolder, options);
            await Browser.EnsureCoreWebView2Async(environment);

            var core = Browser.CoreWebView2;
            core.Settings.AreDevToolsEnabled = false;
            core.Settings.IsStatusBarEnabled = false;
            core.Settings.IsZoomControlEnabled = true;
            core.Settings.AreDefaultContextMenusEnabled = true;
            core.NavigationStarting += Browser_NavigationStarting;
            core.NavigationCompleted += Browser_NavigationCompleted;
            core.SourceChanged += Browser_SourceChanged;
            core.DocumentTitleChanged += Browser_DocumentTitleChanged;
            core.HistoryChanged += Browser_HistoryChanged;
            core.NewWindowRequested += Browser_NewWindowRequested;

            _browserInitialized = true;
            core.Navigate(SoundCloudHome);
            BrowserOverlay.Visibility = Visibility.Collapsed;
            ConnectionStatus.Text = "Браузер готов. Сетевой маршрут применён.";
            PageStatusText.Text = "Подключено";
        }
        catch (Exception ex)
        {
            BrowserStatusText.Text = $"Не удалось запустить встроенный браузер. Проверь наличие Microsoft Edge WebView2 Runtime.\n\n{ex.Message}";
            RetryBrowserButton.Visibility = Visibility.Visible;
            ConnectionStatus.Text = "Ошибка запуска WebView2.";
            PageStatusText.Text = "Браузер недоступен";
        }
        finally { _browserInitializationInProgress = false; }
    }

    private static string BuildBrowserArguments(NetworkSettings settings)
    {
        if (settings.Mode == NetworkMode.Direct) return "--no-proxy-server";
        if (settings.Mode == NetworkMode.SystemVpn) return string.Empty;
        if (!Uri.TryCreate(settings.ProxyAddress, UriKind.Absolute, out var proxyUri) ||
            string.IsNullOrWhiteSpace(proxyUri.Host) || proxyUri.Port is < 1 or > 65535)
            throw new InvalidOperationException("Укажи корректный адрес прокси с портом.");
        if (proxyUri.Scheme is not ("http" or "https" or "socks5"))
            throw new InvalidOperationException("Поддерживаются HTTP, HTTPS и SOCKS5 прокси.");
        if (!string.IsNullOrEmpty(proxyUri.UserInfo))
            throw new InvalidOperationException("Прокси с логином и паролем пока не поддерживается. Укажи адрес без учётных данных.");
        return $"--proxy-server={proxyUri.Scheme}://{proxyUri.Host}:{proxyUri.Port}";
    }

    private void Browser_NavigationStarting(object? sender, CoreWebView2NavigationStartingEventArgs e)
    {
        if (!Uri.TryCreate(e.Uri, UriKind.Absolute, out var uri) || uri.Scheme is not ("https" or "http"))
        {
            e.Cancel = true;
            return;
        }
        PageStatusText.Text = "Загрузка страницы…";
        AddressBox.Text = uri.ToString();
    }

    private void Browser_NavigationCompleted(object? sender, CoreWebView2NavigationCompletedEventArgs e)
    {
        PageStatusText.Text = e.IsSuccess ? "Страница загружена" : $"Ошибка загрузки: {e.WebErrorStatus}";
        UpdateNavigationButtons();
    }

    private void Browser_SourceChanged(object? sender, CoreWebView2SourceChangedEventArgs e)
    {
        if (Uri.TryCreate(Browser.Source?.ToString(), UriKind.Absolute, out var uri)) AddressBox.Text = uri.ToString();
    }

    private void Browser_DocumentTitleChanged(object? sender, object e)
    {
        var pageTitle = Browser.CoreWebView2?.DocumentTitle;
        if (!string.IsNullOrWhiteSpace(pageTitle)) Title = $"SoundCloudPort — {pageTitle}";
    }

    private void Browser_HistoryChanged(object? sender, object e) => UpdateNavigationButtons();

    private void Browser_NewWindowRequested(object? sender, CoreWebView2NewWindowRequestedEventArgs e)
    {
        e.Handled = true;
        if (Uri.TryCreate(e.Uri, UriKind.Absolute, out var uri) && uri.Scheme is "https" or "http")
            Browser.CoreWebView2.Navigate(uri.ToString());
    }

    private void UpdateNavigationButtons()
    {
        if (Browser.CoreWebView2 is not { } core) return;
        BackButton.IsEnabled = core.CanGoBack;
        ForwardButton.IsEnabled = core.CanGoForward;
    }

    private void NavigateTo(string relativePath)
    {
        if (Browser.CoreWebView2 is not null)
            Browser.CoreWebView2.Navigate(new Uri(new Uri(SoundCloudHome), relativePath).ToString());
    }

    private void Home_Click(object sender, RoutedEventArgs e) => NavigateTo("/");
    private void Discover_Click(object sender, RoutedEventArgs e) => NavigateTo("/discover");
    private void Stream_Click(object sender, RoutedEventArgs e) => NavigateTo("/you/stream");
    private void Likes_Click(object sender, RoutedEventArgs e) => NavigateTo("/you/likes");

    private void Back_Click(object sender, RoutedEventArgs e)
    {
        if (Browser.CoreWebView2?.CanGoBack == true) Browser.CoreWebView2.GoBack();
    }

    private void Forward_Click(object sender, RoutedEventArgs e)
    {
        if (Browser.CoreWebView2?.CanGoForward == true) Browser.CoreWebView2.GoForward();
    }

    private void Reload_Click(object sender, RoutedEventArgs e) => Browser.CoreWebView2?.Reload();

    private void AddressBox_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key != Key.Enter) return;
        NavigateAddress();
        e.Handled = true;
    }

    private void NavigateAddress()
    {
        var value = AddressBox.Text.Trim();
        if (string.IsNullOrWhiteSpace(value)) return;
        if (!value.Contains("://", StringComparison.Ordinal)) value = "https://" + value;
        if (!Uri.TryCreate(value, UriKind.Absolute, out var uri) || uri.Scheme != Uri.UriSchemeHttps ||
            !(uri.Host.Equals("soundcloud.com", StringComparison.OrdinalIgnoreCase) ||
              uri.Host.EndsWith(".soundcloud.com", StringComparison.OrdinalIgnoreCase)))
        {
            MessageBox.Show("Для адресной строки разрешены только HTTPS-адреса SoundCloud.", "SoundCloudPort",
                MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        Browser.CoreWebView2?.Navigate(uri.ToString());
    }

    private void OpenExternal_Click(object sender, RoutedEventArgs e)
    {
        if (Uri.TryCreate(Browser.Source?.ToString(), UriKind.Absolute, out var uri) && uri.Scheme == Uri.UriSchemeHttps)
            Process.Start(new ProcessStartInfo(uri.ToString()) { UseShellExecute = true });
    }

    private async void RetryBrowser_Click(object sender, RoutedEventArgs e) => await InitializeBrowserAsync();

    private void SaveNetwork_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var settings = ReadSettings();
            using var validationClient = NetworkClientFactory.Create(settings);
            AppSettingsStore.Save(settings);
            ConnectionStatus.Text = "Настройки сохранены. Перезапусти приложение для применения к браузеру.";
            MessageBox.Show("Настройки сети сохранены. Чтобы WebView2 применил новый маршрут, полностью перезапусти SoundCloudPort.",
                "SoundCloudPort", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidOperationException)
        {
            ConnectionStatus.Text = $"Не удалось сохранить настройки: {ex.Message}";
        }
    }

    private async void TestConnection_Click(object sender, RoutedEventArgs e)
    {
        TestConnectionButton.IsEnabled = false;
        ConnectionStatus.Text = "Проверяем сетевой маршрут…";
        try
        {
            using var client = NetworkClientFactory.Create(ReadSettings());
            using var response = await client.GetAsync("https://soundcloud.com/");
            ConnectionStatus.Text = $"SoundCloud ответил: HTTP {(int)response.StatusCode}. Для изменения маршрута браузера перезапусти приложение.";
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or InvalidOperationException or WebException or IOException)
        {
            ConnectionStatus.Text = $"Не удалось подключиться: {ex.Message}";
        }
        finally { TestConnectionButton.IsEnabled = true; }
    }

    protected override void OnClosed(EventArgs e)
    {
        try { AppSettingsStore.Save(ReadSettings()); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            MessageBox.Show($"Не удалось сохранить сетевые настройки: {ex.Message}", "SoundCloudPort",
                MessageBoxButton.OK, MessageBoxImage.Warning);
        }
        base.OnClosed(e);
    }
}
