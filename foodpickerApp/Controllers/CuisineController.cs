using foodpickerApp.Models;
using foodpickerApp.Services;

namespace foodpickerApp.Controllers;

public class CuisineController
{
    private readonly ICuisineService _cuisineService;
    private readonly Random _random = new();

    public CuisineController(ICuisineService cuisineService)
    {
        _cuisineService = cuisineService;
    }

    public async Task<List<Cuisine>> GetAllCuisinesAsync()
    {
        return await _cuisineService.GetAllCuisinesAsync();
    }

    public async Task<Cuisine?> PickRandomCuisineAsync()
    {
        var cuisines = await _cuisineService.GetAllCuisinesAsync();

        if (cuisines == null || cuisines.Count == 0)
            return null;

        int index = _random.Next(cuisines.Count);
        return cuisines[index];
    }
}