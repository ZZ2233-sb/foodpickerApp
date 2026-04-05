using foodpickerApp.Models;

namespace foodpickerApp.Services;

public interface IHistoryService
{
    Task<List<FoodHistory>> GetHistoryAsync();

    Task SaveHistoryAsync(FoodHistory item);

    Task DeleteHistoryAsync(int id);

    Task UpdateHistoryImageAsync(int id, string imagePath);
}