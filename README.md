# SoundCloudPort

Windows desktop client prototype built with C# and WPF (.NET 10).

## Current scope

- Dark desktop shell and navigation layout.
- Network route selection: direct, custom proxy, or system VPN.
- Basic connectivity check against the SoundCloud API host.
- Initial separation of UI, models, and network client construction.

## Build

Requirements:
- Windows 10/11
- .NET 10 SDK
- Visual Studio Build Tools / .NET desktop build workload

From the repository root:

```powershell
dotnet build .\SoundCloudPort\SoundCloudPort.csproj -c Release
dotnet run --project .\SoundCloudPort\SoundCloudPort.csproj
```

## Not implemented yet

OAuth sign-in, API-backed discovery/library, audio playback, persistent settings, installer, and portable publishing are future milestones. API integration will follow SoundCloud's official developer terms and attribution requirements. The application does not download or bypass protection on tracks.

## Rust migration

The code is being structured so networking and domain logic can later be ported behind equivalent interfaces. WPF will remain the initial Windows UI prototype; a future Rust UI can replace it independently.
