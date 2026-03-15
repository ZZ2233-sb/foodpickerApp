using foodpickerApp.Models;
using foodpickerApp.Services;

namespace foodpickerApp.Controllers;

public class HistoryController
{
    private readonly IHistoryService _historyService;

    public HistoryController(IHistoryService historyService)
    {
        _historyService = historyService;
    }

    public async Task<List<FoodHistory>> GetHistoryAsync()
    {
        return await _historyService.GetHistoryAsync();
    }
}