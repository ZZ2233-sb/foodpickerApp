using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Devices.Sensors;

namespace foodpickerApp.Services;

public class MapService : IMapService
{
    public async Task OpenDishSearchAsync(string dishName)
    {
        if (string.IsNullOrWhiteSpace(dishName))
            return;

        string query = Uri.EscapeDataString(dishName.Trim());
        string url = $"https://www.google.com/maps/search/?api=1&query={query}";

        await Launcher.Default.OpenAsync(url);
    }

    public async Task OpenDishSearchAsync(string dishName, Location? location)
    {
        if (string.IsNullOrWhiteSpace(dishName))
            return;

        if (location == null)
        {
            await OpenDishSearchAsync(dishName);
            return;
        }

        string enhancedQuery =
            $"{dishName.Trim()} near {location.Latitude:F5},{location.Longitude:F5}";

        string query = Uri.EscapeDataString(enhancedQuery);
        string url = $"https://www.google.com/maps/search/?api=1&query={query}";

        await Launcher.Default.OpenAsync(url);
    }
}