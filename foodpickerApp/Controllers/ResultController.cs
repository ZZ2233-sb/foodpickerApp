using foodpickerApp.Models;
using foodpickerApp.Services;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Devices.Sensors;

namespace foodpickerApp.Controllers;

public class ResultController
{
    private readonly IMapService _mapService;
    private readonly IHistoryService _historyService;
    private readonly ILocationService _locationService;

    public ResultController(
        IMapService mapService,
        IHistoryService historyService,
        ILocationService locationService)
    {
        _mapService = mapService;
        _historyService = historyService;
        _locationService = locationService;
    }

    public async Task OpenDishSearchInMapsAsync(string dishName)
    {
        await _mapService.OpenDishSearchAsync(dishName);
    }

    public async Task<bool> TryOpenDishSearchInMapsWithLocationAsync(string dishName)
    {
        var status = await Permissions.CheckStatusAsync<Permissions.LocationWhenInUse>();

        if (status != PermissionStatus.Granted)
        {
            status = await Permissions.RequestAsync<Permissions.LocationWhenInUse>();
        }

        if (status != PermissionStatus.Granted)
        {
            return false;
        }

        var location = await _locationService.GetCurrentLocationAsync();

        if (location == null)
        {
            return false;
        }

        await _mapService.OpenDishSearchAsync(dishName, location);
        return true;
    }

    public async Task SaveHistoryAsync(string cuisineName, string dishName)
    {
        var historyItem = new FoodHistory
        {
            CuisineName = cuisineName,
            DishName = dishName,
            SelectedAt = DateTime.Now,
            ImagePath = string.Empty
        };

        await _historyService.SaveHistoryAsync(historyItem);
    }
}