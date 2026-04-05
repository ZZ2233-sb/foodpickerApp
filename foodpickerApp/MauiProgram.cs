using foodpickerApp.Controllers;
using foodpickerApp.Data;
using foodpickerApp.Services;
using foodpickerApp.Views;
using Microsoft.Extensions.Logging;
using Plugin.Maui.Audio;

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
        builder.Services.AddSingleton(AudioManager.Current);
        // Services
        builder.Services.AddSingleton<ICuisineService, CuisineService>();
        builder.Services.AddSingleton<IDishService, DishService>();
        builder.Services.AddSingleton<IMapService, MapService>();
        builder.Services.AddSingleton<IHistoryService, HistoryService>();
        builder.Services.AddSingleton<ISettingsService, SettingsService>();
        builder.Services.AddSingleton<IFeedbackService, FeedbackService>();
        builder.Services.AddSingleton<ILocationService, LocationService>();
        builder.Services.AddSingleton<IPhotoService, PhotoService>();
        builder.Services.AddSingleton<ISoundService, SoundService>();
        builder.Services.AddSingleton<AppDatabase>();


        // Controllers
        builder.Services.AddTransient<CuisineController>();
        builder.Services.AddTransient<DishController>();
        builder.Services.AddTransient<ResultController>();
        builder.Services.AddTransient<HistoryController>();
        builder.Services.AddTransient<SettingsController>();
        builder.Services.AddTransient<ManageFoodController>();

        // Views
        builder.Services.AddSingleton<HomePage>();
        builder.Services.AddTransient<CuisinePickerPage>();
        builder.Services.AddTransient<DishPickerPage>();
        builder.Services.AddTransient<ResultPage>();
        builder.Services.AddTransient<HistoryPage>();
        builder.Services.AddTransient<SettingsPage>();
        builder.Services.AddSingleton<AppShell>();
        builder.Services.AddTransient<ManageFoodPage>();

        return builder.Build();
    }
}