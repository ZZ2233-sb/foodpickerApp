using System.Text.Json;
using foodpickerApp.Models;

namespace foodpickerApp.Services;

public class SettingsService : ISettingsService
{
    private readonly string _filePath;

    public SettingsService()
    {
        _filePath = Path.Combine(FileSystem.AppDataDirectory, "app_settings.json");
    }

    public async Task<AppSettings> GetSettingsAsync()
    {
        if (!File.Exists(_filePath))
            return new AppSettings();

        var json = await File.ReadAllTextAsync(_filePath);

        if (string.IsNullOrWhiteSpace(json))
            return new AppSettings();

        return JsonSerializer.Deserialize<AppSettings>(json) ?? new AppSettings();
    }

    public async Task SaveSettingsAsync(AppSettings settings)
    {
        var json = JsonSerializer.Serialize(settings, new JsonSerializerOptions
        {
            WriteIndented = true
        });

        await File.WriteAllTextAsync(_filePath, json);
    }
}