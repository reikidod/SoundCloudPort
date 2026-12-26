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
    public string ProxyAddress { get; set; } = "http://127.0.0.1:8080";
}
