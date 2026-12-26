using System.Buffers.Binary;
using System.Globalization;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Sockets;
using System.Text;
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
            if (!Uri.TryCreate(settings.ProxyAddress, UriKind.Absolute, out var proxyUri) ||
                string.IsNullOrWhiteSpace(proxyUri.Host) || proxyUri.Port is < 1 or > 65535)
            {
                throw new InvalidOperationException("Укажи корректный адрес прокси с портом.");
            }

            switch (proxyUri.Scheme.ToLowerInvariant())
            {
                case "http":
                case "https":
                    handler.Proxy = new WebProxy(proxyUri);
                    handler.UseProxy = true;
                    break;
                case "socks5":
                    handler.ConnectCallback = (context, token) =>
                        ConnectThroughSocks5Async(context, proxyUri, token);
                    handler.UseProxy = false;
                    break;
                default:
                    throw new InvalidOperationException(
                        "Поддерживаются HTTP, HTTPS и SOCKS5 прокси. Примеры: http://127.0.0.1:8080 или socks5://127.0.0.1:1080.");
            }
        }
        else
        {
            // Windows VPN clients route traffic at the OS level.
            handler.UseProxy = false;
        }

        return new HttpClient(handler)
        {
            Timeout = TimeSpan.FromSeconds(25)
        };
    }

    private static async ValueTask<Stream> ConnectThroughSocks5Async(
        SocketsHttpConnectionContext context,
        Uri proxyUri,
        CancellationToken cancellationToken)
    {
        var client = new TcpClient();
        try
        {
            await client.ConnectAsync(proxyUri.Host, proxyUri.Port, cancellationToken);
            var stream = client.GetStream();

            // SOCKS5 greeting: version 5, one method, no authentication.
            await stream.WriteAsync(new byte[] { 5, 1, 0 }, cancellationToken);
            var greeting = new byte[2];
            await stream.ReadExactlyAsync(greeting, cancellationToken);
            if (greeting[0] != 5 || greeting[1] != 0)
                throw new IOException("SOCKS5 сервер не поддерживает подключение без авторизации.");

            var targetHost = context.DnsEndPoint.Host;
            byte[] address;
            byte addressType;
            if (IPAddress.TryParse(targetHost, out var ipAddress))
            {
                address = ipAddress.GetAddressBytes();
                addressType = ipAddress.AddressFamily == AddressFamily.InterNetworkV6 ? (byte)4 : (byte)1;
            }
            else
            {
                address = Encoding.ASCII.GetBytes(new IdnMapping().GetAscii(targetHost));
                if (address.Length is 0 or > 255)
                    throw new IOException("Некорректное доменное имя для SOCKS5.");
                addressType = 3;
            }

            var port = new byte[2];
            BinaryPrimitives.WriteUInt16BigEndian(port, checked((ushort)context.DnsEndPoint.Port));

            using var request = new MemoryStream();
            request.Write(new byte[] { 5, 1, 0, addressType });
            if (addressType == 3)
                request.WriteByte((byte)address.Length);
            request.Write(address);
            request.Write(port);
            await stream.WriteAsync(request.ToArray(), cancellationToken);

            var reply = new byte[4];
            await stream.ReadExactlyAsync(reply, cancellationToken);
            if (reply[0] != 5 || reply[1] != 0)
                throw new IOException($"SOCKS5 не смог подключиться к серверу назначения (код {reply[1]}).");

            var boundAddressLength = reply[3] switch
            {
                1 => 4,
                4 => 16,
                3 => await ReadDomainLengthAsync(stream, cancellationToken),
                _ => throw new IOException("SOCKS5 вернул неизвестный тип адреса.")
            };
            var discard = new byte[boundAddressLength + 2];
            await stream.ReadExactlyAsync(discard, cancellationToken);
            return stream;
        }
        catch
        {
            client.Dispose();
            throw;
        }
    }

    private static async Task<int> ReadDomainLengthAsync(Stream stream, CancellationToken cancellationToken)
    {
        var length = new byte[1];
        await stream.ReadExactlyAsync(length, cancellationToken);
        return length[0];
    }
}
