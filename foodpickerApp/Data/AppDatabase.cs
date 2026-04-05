using SQLite;
using foodpickerApp.Models;

namespace foodpickerApp.Data;

public class AppDatabase
{
    private SQLiteAsyncConnection? _database;

    private async Task InitAsync()
    {
        if (_database is not null)
            return;

        _database = new SQLiteAsyncConnection(DbConstants.DatabasePath, DbConstants.Flags);

        await _database.CreateTableAsync<FoodHistory>();
    }

    public async Task<List<FoodHistory>> GetHistoryAsync()
    {
        await InitAsync();
        return await _database!.Table<FoodHistory>()
            .OrderByDescending(x => x.SelectedAt)
            .ToListAsync();
    }

    public async Task SaveHistoryAsync(FoodHistory item)
    {
        await InitAsync();

        if (item.Id != 0)
            await _database!.UpdateAsync(item);
        else
            await _database!.InsertAsync(item);
    }

    public async Task DeleteHistoryAsync(int id)
    {
        await InitAsync();
        await _database!.DeleteAsync<FoodHistory>(id);
    }

    public async Task UpdateHistoryImageAsync(int id, string imagePath)
    {
        await InitAsync();

        var item = await _database!.Table<FoodHistory>()
            .FirstOrDefaultAsync(x => x.Id == id);

        if (item is null)
            return;

        item.ImagePath = imagePath ?? string.Empty;
        await _database.UpdateAsync(item);
    }
}