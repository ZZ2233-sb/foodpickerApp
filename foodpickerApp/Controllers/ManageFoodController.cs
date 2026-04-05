using foodpickerApp.Models;
using foodpickerApp.Services;

namespace foodpickerApp.Controllers;

public class ManageFoodController
{
    private readonly ICuisineService _cuisineService;
    private readonly IDishService _dishService;

    public ManageFoodController(ICuisineService cuisineService, IDishService dishService)
    {
        _cuisineService = cuisineService;
        _dishService = dishService;
    }

    public async Task<List<Cuisine>> GetAllCuisinesAsync()
    {
        return await _cuisineService.GetAllCuisinesAsync();
    }

    public async Task AddCuisineAsync(string cuisineName)
    {
        await _cuisineService.AddCuisineAsync(cuisineName);
    }

    public async Task DeleteCuisineAsync(int cuisineId)
    {
        await _cuisineService.DeleteCuisineAsync(cuisineId);
    }

    public async Task<List<Dish>> GetDishesByCuisineIdAsync(int cuisineId)
    {
        return await _dishService.GetDishesByCuisineIdAsync(cuisineId);
    }

    public async Task AddDishAsync(int cuisineId, string dishName)
    {
        await _dishService.AddDishAsync(cuisineId, dishName);
    }

    public async Task DeleteDishAsync(int dishId)
    {
        await _dishService.DeleteDishAsync(dishId);
    }
}