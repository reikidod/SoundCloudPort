using System.Net;
using System.Net.Http;
using SoundCloudPort.Models;

namespace SoundCloudPort.Services;

public static class NetworkClientFactory
{
    public static HttpClient Create(NetworkSettings settings)
    {
        var handler = new SocketsHttpHandler
        {
            ConnectTimeout = TimeSpan.FromSeconds(12),
            PooledConnectionLifetime = TimeSpan.FromMinutes(5)
        };

        if (settings.Mode == NetworkMode.CustomProxy)
        {
            if (!Uri.TryCreate(settings.ProxyAddress, UriKind.Absolute, out var proxyUri))
                throw new InvalidOperationException("Укажи корректный адрес прокси.");

            if (proxyUri.Scheme is not ("http" or "https"))
                throw new InvalidOperationException("На этом этапе поддерживаются HTTP и HTTPS прокси. Поддержку SOCKS5 добавим отдельным сетевым модулем.");

            handler.Proxy = new WebProxy(proxyUri);
            handler.UseProxy = true;
        }
        else
        {
            // Direct and System VPN use Windows system routing.
            handler.UseProxy = false;
        }

        return new HttpClient(handler)
        {
            Timeout = TimeSpan.FromSeconds(20)
        };
    }
}
