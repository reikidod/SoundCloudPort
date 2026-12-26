# SoundCloudPort

A Windows desktop shell for the official SoundCloud website, built with C# / WPF and Microsoft Edge WebView2.

## Current version: 0.3.0

- Native Windows desktop window with a SoundCloud-inspired dark theme.
- Embedded official SoundCloud website powered by WebView2.
- Persistent browser profile and website sign-in session.
- In-app navigation for Home, Discover, Stream, and Likes.
- Browser back, forward, reload, and SoundCloud-only address entry.
- Direct, system VPN / proxy, HTTP(S), and SOCKS5 network routing.
- Network settings stored in the user's AppData SoundCloudPort folder.
- WebView2 profile stored in the user's LocalAppData SoundCloudPort folder.

## Important usage and compliance notes

SoundCloudPort displays the official SoundCloud website inside an embedded browser. Authentication, browsing, and playback are handled by the website itself. The application does not intercept, extract, download, or store audio streams, and does not inject scripts into SoundCloud pages or bypass access controls.

Embedding the website does not override SoundCloud's terms or guarantee that every embedded-browser use case is approved. Distribution and use must comply with SoundCloud's Website Terms and applicable policies. API features are intentionally not used for website playback.

## Requirements

- Windows 10 / 11
- Microsoft Edge WebView2 Runtime (normally installed with current Microsoft Edge / Windows)

If WebView2 Runtime is missing, install the Evergreen Runtime from Microsoft's official page:
https://developer.microsoft.com/microsoft-edge/webview2/

## Build

Install the .NET 10 SDK, then run:

    dotnet restore .\SoundCloudPort\SoundCloudPort.csproj
    dotnet build .\SoundCloudPort\SoundCloudPort.csproj -c Release
    dotnet run --project .\SoundCloudPort\SoundCloudPort.csproj

## Network routing

- Direct — forces WebView2 to bypass proxy settings.
- System VPN / proxy — uses the Windows network route and system proxy configuration.
- Custom proxy — configures the WebView2 Chromium process and connectivity check to use the selected proxy.

Examples:

- HTTP: http://127.0.0.1:8080
- HTTPS: https://proxy.example:8443
- SOCKS5: socks5://127.0.0.1:1080

WebView2 applies proxy arguments when its browser process starts. Restart SoundCloudPort after changing the network route. Proxy username/password authentication is not supported in this initial version.

## Project direction

C# / WPF is the first Windows implementation. Keep the browser shell and platform integration separate from future domain logic so the native shell can be ported to Rust later if needed.
