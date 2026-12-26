# SoundCloudPort

A compact Windows desktop music-player interface prototype built with C# and WPF.

## Version 0.4.0

This release implements the supplied SoundCloudPort visual design as a native WPF interface:
- Compact custom title bar with BPM indicator and window controls.
- Track header, artist and genre chips, orange like counter.
- Generated waveform with playback position and section markers.
- Comment field and send action placeholder.
- Transport controls, volume slider, shuffle and repeat states.
- Queue cards with current-track highlight and like toggles.
- No WebView2 dependency and no separate browser runtime required.

## Demo mode and audio

The current track list and waveform are demonstration data. Playback buttons currently update the local UI state only. No audio is streamed, extracted, downloaded, or stored. Connecting a real audio source requires an approved integration and must comply with SoundCloud's terms and API policies.

## Requirements

- Windows 10 / 11
- .NET 10 Desktop Runtime for framework-dependent builds (the GitHub portable package is published self-contained).

## Build

    dotnet restore .\SoundCloudPort\SoundCloudPort.csproj
    dotnet build .\SoundCloudPort\SoundCloudPort.csproj -c Release
    dotnet run --project .\SoundCloudPort\SoundCloudPort.csproj

## Project direction

C# / WPF is the first Windows implementation. Keep the visual shell independent from future audio-source integrations so the application can be ported to Rust later.
