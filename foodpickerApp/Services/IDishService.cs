using foodpickerApp.Models;

namespace foodpickerApp.Services;

public interface IDishService
{
    Task<List<Dish>> GetDishesByCuisineIdAsync(int cuisineId);
}