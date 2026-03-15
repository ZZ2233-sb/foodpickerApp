using System.Text.Json;
using foodpickerApp.Models;

namespace foodpickerApp.Services;

public class HistoryService : IHistoryService
{
    private readonly string _filePath;

    public HistoryService()
    {
        _filePath = Path.Combine(FileSystem.AppDataDirectory, "food_history.json");
    }

    public async Task<List<FoodHistory>> GetHistoryAsync()
    {
        if (!File.Exists(_filePath))
            return new List<FoodHistory>();

        var json = await File.ReadAllTextAsync(_filePath);

        if (string.IsNullOrWhiteSpace(json))
            return new List<FoodHistory>();

        return JsonSerializer.Deserialize<List<FoodHistory>>(json) ?? new List<FoodHistory>();
    }

    public async Task SaveHistoryAsync(FoodHistory item)
    {
        var history = await GetHistoryAsync();

        item.Id = history.Count == 0 ? 1 : history.Max(x => x.Id) + 1;
        history.Add(item);

        var json = JsonSerializer.Serialize(history, new JsonSerializerOptions
        {
            WriteIndented = true
        });

        await File.WriteAllTextAsync(_filePath, json);
    }
}