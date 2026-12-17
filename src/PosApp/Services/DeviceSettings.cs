using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace PosApp.Services;

// Settings for this till only (not shared through the database), stored as
// %LocalAppData%\PosApp\settings.json. A bar till might run dark while the
// office PC runs light.
public class DeviceSettings
{
    private static readonly string FilePath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "PosApp", "settings.json");

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        Converters = { new JsonStringEnumConverter() }
    };

    public AppTheme Theme { get; set; } = AppTheme.Dark;

    // A missing or damaged file just means default settings.
    public static DeviceSettings Load()
    {
        try
        {
            return File.Exists(FilePath)
                ? JsonSerializer.Deserialize<DeviceSettings>(File.ReadAllText(FilePath), JsonOptions) ?? new()
                : new();
        }
        catch (Exception e) when (e is IOException or JsonException or UnauthorizedAccessException)
        {
            return new();
        }
    }

    public void Save()
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(FilePath)!);
            File.WriteAllText(FilePath, JsonSerializer.Serialize(this, JsonOptions));
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            // Not worth interrupting service over; the setting just won't stick.
        }
    }
}
