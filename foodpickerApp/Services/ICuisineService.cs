using foodpickerApp.Models;

namespace foodpickerApp.Services;

public interface ICuisineService
{
    Task<List<Cuisine>> GetAllCuisinesAsync();
    Task AddCuisineAsync(string cuisineName);
    Task DeleteCuisineAsync(int cuisineId);
}