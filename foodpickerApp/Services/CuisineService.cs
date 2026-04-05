using System.Text.Json;
using foodpickerApp.Models;

namespace foodpickerApp.Services;

public class CuisineService : ICuisineService
{
    private readonly string _filePath;

    public CuisineService()
    {
        _filePath = Path.Combine(FileSystem.AppDataDirectory, "cuisines.json");
    }

    public async Task<List<Cuisine>> GetAllCuisinesAsync()
    {
        return await LoadCuisinesAsync();
    }

    public async Task AddCuisineAsync(string cuisineName)
    {
        if (string.IsNullOrWhiteSpace(cuisineName))
            return;

        var cuisines = await LoadCuisinesAsync();

        bool exists = cuisines.Any(c =>
            c.Name.Equals(cuisineName.Trim(), StringComparison.OrdinalIgnoreCase));

        if (!exists)
        {
            int newId = cuisines.Count == 0 ? 1 : cuisines.Max(c => c.Id) + 1;

            cuisines.Add(new Cuisine
            {
                Id = newId,
                Name = cuisineName.Trim()
            });

            await SaveCuisinesAsync(cuisines);
        }
    }

    public async Task DeleteCuisineAsync(int cuisineId)
    {
        var cuisines = await LoadCuisinesAsync();
        var target = cuisines.FirstOrDefault(c => c.Id == cuisineId);

        if (target != null)
        {
            cuisines.Remove(target);
            await SaveCuisinesAsync(cuisines);
        }
    }

    private async Task<List<Cuisine>> LoadCuisinesAsync()
    {
        if (!File.Exists(_filePath))
        {
            var defaultCuisines = GetDefaultCuisines();
            await SaveCuisinesAsync(defaultCuisines);
            return defaultCuisines.OrderBy(c => c.Name).ToList();
        }

        var json = await File.ReadAllTextAsync(_filePath);

        if (string.IsNullOrWhiteSpace(json))
        {
            var defaultCuisines = GetDefaultCuisines();
            await SaveCuisinesAsync(defaultCuisines);
            return defaultCuisines.OrderBy(c => c.Name).ToList();
        }

        var cuisines = JsonSerializer.Deserialize<List<Cuisine>>(json) ?? new List<Cuisine>();
        return cuisines.OrderBy(c => c.Name).ToList();
    }

    private async Task SaveCuisinesAsync(List<Cuisine> cuisines)
    {
        var json = JsonSerializer.Serialize(cuisines, new JsonSerializerOptions
        {
            WriteIndented = true
        });

        await File.WriteAllTextAsync(_filePath, json);
    }

    private List<Cuisine> GetDefaultCuisines()
    {
        return new List<Cuisine>
        {
            new Cuisine { Id = 1, Name = "Japanese" },
            new Cuisine { Id = 2, Name = "Thai" },
            new Cuisine { Id = 3, Name = "Chinese" },
            new Cuisine { Id = 4, Name = "Korean" },
            new Cuisine { Id = 5, Name = "Western" },
            new Cuisine { Id = 6, Name = "Fast Food" }
        };
    }
}