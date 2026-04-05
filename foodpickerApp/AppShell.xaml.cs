using foodpickerApp.Views;

namespace foodpickerApp;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        Routing.RegisterRoute(nameof(CuisinePickerPage), typeof(CuisinePickerPage));
        Routing.RegisterRoute(nameof(DishPickerPage), typeof(DishPickerPage));
        Routing.RegisterRoute(nameof(ResultPage), typeof(ResultPage));
        Routing.RegisterRoute(nameof(HistoryPage), typeof(HistoryPage));
        Routing.RegisterRoute(nameof(SettingsPage), typeof(SettingsPage));
        Routing.RegisterRoute(nameof(ManageFoodPage), typeof(ManageFoodPage));
    }
}