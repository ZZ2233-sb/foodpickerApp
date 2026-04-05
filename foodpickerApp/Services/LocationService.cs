using Microsoft.Maui.Devices.Sensors;

namespace foodpickerApp.Services;

public class LocationService : ILocationService
{
    public async Task<Location?> GetCurrentLocationAsync()
    {
        try
        {
            var request = new GeolocationRequest(
                GeolocationAccuracy.Medium,
                TimeSpan.FromSeconds(10));

            using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(12));

            var location = await Geolocation.Default.GetLocationAsync(request, cts.Token);
            return location;
        }
        catch
        {
            return null;
        }
    }
}