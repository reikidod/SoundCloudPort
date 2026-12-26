# SoundCloudPort

Windows desktop client prototype built with C# and WPF (.NET 10).

## Current scope

- Dark desktop shell and navigation layout.
- Network route selection: direct, custom HTTP/HTTPS proxy, or system VPN.
- Basic connectivity check against the SoundCloud API host.
- Initial separation of UI, models, and network client construction.

## Download

The GitHub Releases page contains the self-contained Windows x64 prototype build. It does not require a separate .NET runtime installation.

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

## Current limitations

This is an early technical prototype, not a complete SoundCloud player. OAuth sign-in, API-backed discovery/library, audio playback, persistent settings, SOCKS5 proxy support, and an installer are not implemented yet. API integration will follow SoundCloud's official developer terms and attribution requirements. The application does not download tracks or bypass content protection.

## Rust migration

The code is being structured so networking and domain logic can later be ported behind equivalent interfaces. WPF is the initial Windows UI prototype; a future Rust UI can replace it independently.
