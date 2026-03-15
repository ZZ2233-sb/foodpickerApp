using foodpickerApp.Models;

namespace foodpickerApp.Services;

public interface IHistoryService
{
    Task<List<FoodHistory>> GetHistoryAsync();
    Task SaveHistoryAsync(FoodHistory item);
}