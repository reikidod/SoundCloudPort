namespace SoundCloudPort.Models;

public enum NetworkMode
{
    Direct,
    CustomProxy,
    SystemVpn
}

public sealed class NetworkSettings
{
    public NetworkMode Mode { get; set; } = NetworkMode.Direct;
    public string ProxyAddress { get; set; } = "socks5://127.0.0.1:1080";
}
