using Microsoft.Maui.Devices.Sensors;

namespace foodpickerApp.Services;

public interface ILocationService
{
    Task<Location?> GetCurrentLocationAsync();
}