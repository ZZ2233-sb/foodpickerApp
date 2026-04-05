namespace foodpickerApp.Models;

public class HistoryItemViewModel
{
    public int Id { get; set; }

    public string CuisineName { get; set; } = string.Empty;

    public string DishName { get; set; } = string.Empty;

    public DateTime SelectedAt { get; set; }

    public string ImagePath { get; set; } = string.Empty;

    public string PhotoStatus =>
        string.IsNullOrWhiteSpace(ImagePath) ? "No photo yet" : "Photo attached";

    public bool HasImage =>
        !string.IsNullOrWhiteSpace(ImagePath);
}