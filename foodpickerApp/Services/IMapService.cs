using Microsoft.Maui.Devices.Sensors;

namespace foodpickerApp.Services;

public interface IMapService
{
    Task OpenDishSearchAsync(string dishName);
    Task OpenDishSearchAsync(string dishName, Location? location);
}