namespace foodpickerApp.Services;

public interface IMapService
{
    Task OpenDishSearchAsync(string dishName);
}