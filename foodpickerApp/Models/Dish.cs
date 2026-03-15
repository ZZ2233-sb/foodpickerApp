namespace foodpickerApp.Models;

public class Dish
{
    public int Id { get; set; }
    public int CuisineId { get; set; }
    public string Name { get; set; } = string.Empty;
}