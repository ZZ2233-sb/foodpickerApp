using foodpickerApp.Models;

namespace foodpickerApp.Services;

public class CuisineService : ICuisineService
{
    public Task<List<Cuisine>> GetAllCuisinesAsync()
    {
        var cuisines = new List<Cuisine>
        {
            new Cuisine { Id = 1, Name = "Japanese" },
            new Cuisine { Id = 2, Name = "Thai" },
            new Cuisine { Id = 3, Name = "Chinese" },
            new Cuisine { Id = 4, Name = "Korean" },
            new Cuisine { Id = 5, Name = "Western" },
            new Cuisine { Id = 6, Name = "Fast Food" }
        };

        return Task.FromResult(cuisines);
    }
}