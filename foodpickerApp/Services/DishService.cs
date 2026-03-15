using foodpickerApp.Models;

namespace foodpickerApp.Services;

public class DishService : IDishService
{
    public Task<List<Dish>> GetDishesByCuisineIdAsync(int cuisineId)
    {
        var allDishes = new List<Dish>
        {
            // Japanese
            new Dish { Id = 1, CuisineId = 1, Name = "Ramen" },
            new Dish { Id = 2, CuisineId = 1, Name = "Sushi" },
            new Dish { Id = 3, CuisineId = 1, Name = "Udon" },

            // Thai
            new Dish { Id = 4, CuisineId = 2, Name = "Pad Thai" },
            new Dish { Id = 5, CuisineId = 2, Name = "Tom Yum" },
            new Dish { Id = 6, CuisineId = 2, Name = "Green Curry" },

            // Chinese
            new Dish { Id = 7, CuisineId = 3, Name = "Hotpot" },
            new Dish { Id = 8, CuisineId = 3, Name = "Fried Rice" },
            new Dish { Id = 9, CuisineId = 3, Name = "Dumplings" },

            // Korean
            new Dish { Id = 10, CuisineId = 4, Name = "Bibimbap" },
            new Dish { Id = 11, CuisineId = 4, Name = "Kimchi Stew" },
            new Dish { Id = 12, CuisineId = 4, Name = "Korean BBQ" },

            // Western
            new Dish { Id = 13, CuisineId = 5, Name = "Steak" },
            new Dish { Id = 14, CuisineId = 5, Name = "Pasta" },
            new Dish { Id = 15, CuisineId = 5, Name = "Pizza" },

            // Fast Food
            new Dish { Id = 16, CuisineId = 6, Name = "Burger" },
            new Dish { Id = 17, CuisineId = 6, Name = "Fried Chicken" },
            new Dish { Id = 18, CuisineId = 6, Name = "Fries" }
        };

        var result = allDishes.Where(d => d.CuisineId == cuisineId).ToList();
        return Task.FromResult(result);
    }
}