using foodpickerApp.Models;
using foodpickerApp.Services;

namespace foodpickerApp.Controllers;

public class DishController
{
    private readonly IDishService _dishService;
    private readonly Random _random = new();

    public DishController(IDishService dishService)
    {
        _dishService = dishService;
    }

    public async Task<List<Dish>> GetDishesByCuisineIdAsync(int cuisineId)
    {
        return await _dishService.GetDishesByCuisineIdAsync(cuisineId);
    }

    public async Task<Dish?> PickRandomDishAsync(int cuisineId)
    {
        var dishes = await _dishService.GetDishesByCuisineIdAsync(cuisineId);

        if (dishes == null || dishes.Count == 0)
            return null;

        int index = _random.Next(dishes.Count);
        return dishes[index];
    }
}