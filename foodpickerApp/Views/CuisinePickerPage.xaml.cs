using System.Text.Json;
using foodpickerApp.Controllers;
using foodpickerApp.Helpers;
using foodpickerApp.Models;
using foodpickerApp.Services;

namespace foodpickerApp.Views;

public partial class CuisinePickerPage : ContentPage
{
    private readonly CuisineController _cuisineController;
    private readonly ISettingsService _settingsService;
    private readonly IFeedbackService _feedbackService;
    private readonly ISoundService _soundService;

    private Cuisine? _selectedCuisine;

    public CuisinePickerPage(
        CuisineController cuisineController,
        ISettingsService settingsService,
        IFeedbackService feedbackService,
        ISoundService soundService)
    {
        InitializeComponent();
        _cuisineController = cuisineController;
        _settingsService = settingsService;
        _feedbackService = feedbackService;
        _soundService = soundService;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await UiAnimationHelper.AnimatePageEnterAsync(
            TitleLabel,
            IntroCard,
            ResultCard,
            RandomButton,
            ContinueButton,
            BackButton);
    }

    private async Task PlayFeedbackAsync()
    {
        var settings = await _settingsService.GetSettingsAsync();

        if (settings.EnableVibration)
            _feedbackService.VibrateShort();

        if (settings.EnableSound)
            await _soundService.PlaySuccessSoundAsync();
    }

    private async void OnRandomPickCuisineClicked(object? sender, EventArgs e)
    {
        if (sender is Button button)
            await UiAnimationHelper.AnimateButtonPressAsync(button);

        _selectedCuisine = await _cuisineController.PickRandomCuisineAsync();

        if (_selectedCuisine == null)
        {
            await DisplayAlert("Error", "No cuisine data available.", "OK");
            return;
        }

        CuisineResultLabel.Text = _selectedCuisine.Name;
        await PlayFeedbackAsync();
    }

    private async void OnContinueClicked(object? sender, EventArgs e)
    {
        if (sender is Button button)
            await UiAnimationHelper.AnimateButtonPressAsync(button);

        if (_selectedCuisine == null)
        {
            await DisplayAlert("Notice", "Please pick a cuisine first.", "OK");
            return;
        }

        var json = JsonSerializer.Serialize(_selectedCuisine);
        var encodedJson = Uri.EscapeDataString(json);

        await Shell.Current.GoToAsync($"{nameof(DishPickerPage)}?cuisineJson={encodedJson}");
    }

    private async void OnBackToHomeClicked(object? sender, EventArgs e)
    {
        if (sender is Button button)
            await UiAnimationHelper.AnimateButtonPressAsync(button);

        await Shell.Current.GoToAsync("//HomePage");
    }
}