using foodpickerApp.Models;
using foodpickerApp.Services;

namespace foodpickerApp.Controllers;

public class ResultController
{
    private readonly IMapService _mapService;
    private readonly IHistoryService _historyService;

    public ResultController(IMapService mapService, IHistoryService historyService)
    {
        _mapService = mapService;
        _historyService = historyService;
    }

    public async Task OpenDishSearchInMapsAsync(string dishName)
    {
        await _mapService.OpenDishSearchAsync(dishName);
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