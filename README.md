# SoundCloudPort

Windows desktop client prototype built with C# and WPF (.NET 10). The initial implementation is focused on a reliable network layer and a foundation for an official SoundCloud API client.

## Current release: 0.2.0

- Dark WPF desktop shell with SoundCloud-inspired orange accent.
- Direct connection and Windows VPN routing.
- HTTP and HTTPS proxy support.
- SOCKS5 proxy support (no-auth mode).
- Network settings persist in `%AppData%\SoundCloudPort\settings.json`.
- Connectivity check against the SoundCloud API host.
- Self-contained Windows x64 portable package.

## Download

Get the latest portable Windows x64 build from [GitHub Releases](https://github.com/reikidod/SoundCloudPort/releases). Extract the ZIP and run `SoundCloudPort.exe`. No separate .NET runtime installation is required.

## Network settings

Examples:

- Direct: select **Напрямую**.
- HTTP proxy: `http://127.0.0.1:8080`.
- HTTPS proxy: `https://proxy.example:8443`.
- SOCKS5 proxy: `socks5://127.0.0.1:1080`.

The SOCKS5 implementation currently supports servers that do not require username/password authentication. For a VPN application that creates a Windows network tunnel, select **Системный VPN** or **Напрямую**; both use Windows routing and do not create a separate proxy tunnel.

## Build from source

Requirements:
- Windows 10/11
- .NET 10 SDK
- Visual Studio Build Tools with the .NET desktop build tools

From the repository root:

```powershell
dotnet build .\SoundCloudPort\SoundCloudPort.csproj -c Release
dotnet run --project .\SoundCloudPort\SoundCloudPort.csproj
```

## Next milestones

- Official OAuth 2.1 authorization with PKCE.
- API-backed search, track details, and user library.
- Playback and queue using official stream endpoints.
- Installer and update flow.

OAuth and API features require credentials for a registered SoundCloud application and must comply with SoundCloud's current developer terms, attribution, and playback rules. The application does not download tracks or bypass content protection.

## Rust migration

C# / WPF is the first Windows implementation. Networking and domain logic are separated into services so they can later be ported to Rust behind equivalent interfaces.
