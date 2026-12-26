using System.IO;
using System.Text.Json;
using SoundCloudPort.Models;

namespace SoundCloudPort.Services;

public static class AppSettingsStore
{
    private static readonly string SettingsDirectory = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "SoundCloudPort");

    private static readonly string SettingsPath = Path.Combine(SettingsDirectory, "settings.json");

    public static NetworkSettings Load()
    {
        try
        {
            if (!File.Exists(SettingsPath))
                return new NetworkSettings();

            var json = File.ReadAllText(SettingsPath);
            return JsonSerializer.Deserialize<NetworkSettings>(json) ?? new NetworkSettings();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
        {
            return new NetworkSettings();
        }
    }

    public static void Save(NetworkSettings settings)
    {
        Directory.CreateDirectory(SettingsDirectory);
        var temporaryPath = SettingsPath + ".tmp";
        var json = JsonSerializer.Serialize(settings, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(temporaryPath, json);
        File.Move(temporaryPath, SettingsPath, overwrite: true);
    }
}
