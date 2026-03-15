using foodpickerApp.Controllers;
using foodpickerApp.Services;
using foodpickerApp.Views;
using Microsoft.Extensions.Logging;

namespace foodpickerApp;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();

        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

#if DEBUG
        builder.Logging.AddDebug();
#endif

        // Services
        builder.Services.AddSingleton<ICuisineService, CuisineService>();
        builder.Services.AddSingleton<IDishService, DishService>();
        builder.Services.AddSingleton<IMapService, MapService>();
        builder.Services.AddSingleton<IHistoryService, HistoryService>();
        builder.Services.AddSingleton<ISettingsService, SettingsService>();
        builder.Services.AddSingleton<IFeedbackService, FeedbackService>();

        // Controllers
        builder.Services.AddTransient<CuisineController>();
        builder.Services.AddTransient<DishController>();
        builder.Services.AddTransient<ResultController>();
        builder.Services.AddTransient<HistoryController>();
        builder.Services.AddTransient<SettingsController>();

        // Views
        builder.Services.AddSingleton<HomePage>();
        builder.Services.AddTransient<CuisinePickerPage>();
        builder.Services.AddTransient<DishPickerPage>();
        builder.Services.AddTransient<ResultPage>();
        builder.Services.AddTransient<HistoryPage>();
        builder.Services.AddTransient<SettingsPage>();
        builder.Services.AddSingleton<AppShell>();

        return builder.Build();
    }
}