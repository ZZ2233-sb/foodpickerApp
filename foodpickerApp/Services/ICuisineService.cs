using foodpickerApp.Models;

namespace foodpickerApp.Services;

public interface ICuisineService
{
    Task<List<Cuisine>> GetAllCuisinesAsync();
}