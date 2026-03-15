using Microsoft.Maui.ApplicationModel;

namespace foodpickerApp.Services;

public class MapService : IMapService
{
    public async Task OpenDishSearchAsync(string dishName)
    {
        if (string.IsNullOrWhiteSpace(dishName))
            return;

        var query = Uri.EscapeDataString(dishName);
        var url = $"https://www.google.com/maps/search/{query}";

        await Launcher.Default.OpenAsync(url);
    }
}
