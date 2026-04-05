using foodpickerApp.Models;
using foodpickerApp.Services;

namespace foodpickerApp.Controllers;

public class HistoryController
{
    private readonly IHistoryService _historyService;
    private readonly IMapService _mapService;
    private readonly IPhotoService _photoService;

    public HistoryController(
        IHistoryService historyService,
        IMapService mapService,
        IPhotoService photoService)
    {
        _historyService = historyService;
        _mapService = mapService;
        _photoService = photoService;
    }

    public async Task<List<FoodHistory>> GetHistoryAsync()
    {
        return await _historyService.GetHistoryAsync();
    }

    public async Task DeleteHistoryAsync(int id)
    {
        await _historyService.DeleteHistoryAsync(id);
    }

    public async Task OpenHistoryInMapsAsync(string dishName)
    {
        await _mapService.OpenDishSearchAsync(dishName);
    }

    public async Task UpdateHistoryImageAsync(int id, string imagePath)
    {
        await _historyService.UpdateHistoryImageAsync(id, imagePath);
    }

    public async Task<string?> CaptureOrPickPhotoAsync()
    {
        return await _photoService.CaptureOrPickPhotoAsync();
    }
}