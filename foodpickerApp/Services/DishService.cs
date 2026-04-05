using System.Text.Json;
using foodpickerApp.Models;

namespace foodpickerApp.Services;

public class DishService : IDishService
{
    private readonly string _filePath;

    public DishService()
    {
        _filePath = Path.Combine(FileSystem.AppDataDirectory, "dishes.json");
    }

    public async Task<List<Dish>> GetDishesByCuisineIdAsync(int cuisineId)
    {
        var dishes = await LoadDishesAsync();

        return dishes
            .Where(d => d.CuisineId == cuisineId)
            .OrderBy(d => d.Name)
            .ToList();
    }

    public async Task AddDishAsync(int cuisineId, string dishName)
    {
        if (string.IsNullOrWhiteSpace(dishName))
            return;

        var dishes = await LoadDishesAsync();

        bool exists = dishes.Any(d =>
            d.CuisineId == cuisineId &&
            d.Name.Equals(dishName.Trim(), StringComparison.OrdinalIgnoreCase));

        if (!exists)
        {
            int newId = dishes.Count == 0 ? 1 : dishes.Max(d => d.Id) + 1;

            dishes.Add(new Dish
            {
                Id = newId,
                CuisineId = cuisineId,
                Name = dishName.Trim()
            });

            await SaveDishesAsync(dishes);
        }
    }

    public async Task DeleteDishAsync(int dishId)
    {
        var dishes = await LoadDishesAsync();
        var target = dishes.FirstOrDefault(d => d.Id == dishId);

        if (target != null)
        {
            dishes.Remove(target);
            await SaveDishesAsync(dishes);
        }
    }

    private async Task<List<Dish>> LoadDishesAsync()
    {
        if (!File.Exists(_filePath))
        {
            var defaultDishes = GetDefaultDishes();
            await SaveDishesAsync(defaultDishes);
            return defaultDishes;
        }

        var json = await File.ReadAllTextAsync(_filePath);

        if (string.IsNullOrWhiteSpace(json))
        {
            var defaultDishes = GetDefaultDishes();
            await SaveDishesAsync(defaultDishes);
            return defaultDishes;
        }

        return JsonSerializer.Deserialize<List<Dish>>(json) ?? new List<Dish>();
    }

    private async Task SaveDishesAsync(List<Dish> dishes)
    {
        var json = JsonSerializer.Serialize(dishes, new JsonSerializerOptions
        {
            WriteIndented = true
        });

        await File.WriteAllTextAsync(_filePath, json);
    }

    private List<Dish> GetDefaultDishes()
    {
        return new List<Dish>
        {
            new Dish { Id = 1, CuisineId = 1, Name = "Ramen" },
            new Dish { Id = 2, CuisineId = 1, Name = "Sushi" },
            new Dish { Id = 3, CuisineId = 1, Name = "Udon" },

            new Dish { Id = 4, CuisineId = 2, Name = "Pad Thai" },
            new Dish { Id = 5, CuisineId = 2, Name = "Tom Yum" },
            new Dish { Id = 6, CuisineId = 2, Name = "Green Curry" },

            new Dish { Id = 7, CuisineId = 3, Name = "Hotpot" },
            new Dish { Id = 8, CuisineId = 3, Name = "Fried Rice" },
            new Dish { Id = 9, CuisineId = 3, Name = "Dumplings" },

            new Dish { Id = 10, CuisineId = 4, Name = "Bibimbap" },
            new Dish { Id = 11, CuisineId = 4, Name = "Kimchi Stew" },
            new Dish { Id = 12, CuisineId = 4, Name = "Korean BBQ" },

            new Dish { Id = 13, CuisineId = 5, Name = "Steak" },
            new Dish { Id = 14, CuisineId = 5, Name = "Pasta" },
            new Dish { Id = 15, CuisineId = 5, Name = "Pizza" },

            new Dish { Id = 16, CuisineId = 6, Name = "Burger" },
            new Dish { Id = 17, CuisineId = 6, Name = "Fried Chicken" },
            new Dish { Id = 18, CuisineId = 6, Name = "Fries" }
        };
    }
}