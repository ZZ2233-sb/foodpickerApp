using SQLite;

namespace foodpickerApp.Models;

public class FoodHistory
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    public string CuisineName { get; set; } = string.Empty;

    public string DishName { get; set; } = string.Empty;

    public DateTime SelectedAt { get; set; }

    public string ImagePath { get; set; } = string.Empty;
}