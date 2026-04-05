using foodpickerApp.Data;
using foodpickerApp.Models;

namespace foodpickerApp.Services;

public class HistoryService : IHistoryService
{
    private readonly AppDatabase _database;

    public HistoryService(AppDatabase database)
    {
        _database = database;
    }

    public Task<List<FoodHistory>> GetHistoryAsync()
        => _database.GetHistoryAsync();

    public Task SaveHistoryAsync(FoodHistory item)
        => _database.SaveHistoryAsync(item);

    public Task DeleteHistoryAsync(int id)
        => _database.DeleteHistoryAsync(id);

    public Task UpdateHistoryImageAsync(int id, string imagePath)
        => _database.UpdateHistoryImageAsync(id, imagePath);
}