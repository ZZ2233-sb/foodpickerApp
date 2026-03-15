using foodpickerApp.Models;
using foodpickerApp.Services;

namespace foodpickerApp.Controllers;

public class SettingsController
{
    private readonly ISettingsService _settingsService;

    public SettingsController(ISettingsService settingsService)
    {
        _settingsService = settingsService;
    }

    public async Task<AppSettings> GetSettingsAsync()
    {
        return await _settingsService.GetSettingsAsync();
    }

    public async Task SaveSettingsAsync(AppSettings settings)
    {
        await _settingsService.SaveSettingsAsync(settings);
    }
}