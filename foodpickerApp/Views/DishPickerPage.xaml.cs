using System.Text.Json;
using foodpickerApp.Controllers;
using foodpickerApp.Helpers;
using foodpickerApp.Models;
using foodpickerApp.Services;

namespace foodpickerApp.Views;

[QueryProperty(nameof(CuisineJson), "cuisineJson")]
public partial class DishPickerPage : ContentPage
{
    private readonly DishController _dishController;
    private readonly ISettingsService _settingsService;
    private readonly IFeedbackService _feedbackService;
    private readonly ISoundService _soundService;

    private Cuisine? _selectedCuisine;
    private Dish? _selectedDish;

    public string CuisineJson
    {
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                return;

            var json = Uri.UnescapeDataString(value);
            _selectedCuisine = JsonSerializer.Deserialize<Cuisine>(json);

            if (_selectedCuisine != null)
            {
                CuisineNameLabel.Text = _selectedCuisine.Name;
            }
        }
    }

    public DishPickerPage(
        DishController dishController,
        ISettingsService settingsService,
        IFeedbackService feedbackService,
        ISoundService soundService)
    {
        InitializeComponent();
        _dishController = dishController;
        _settingsService = settingsService;
        _feedbackService = feedbackService;
        _soundService = soundService;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await UiAnimationHelper.AnimatePageEnterAsync(
            TitleLabel,
            CuisineCard,
            DishCard,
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

    private async void OnRandomPickDishClicked(object? sender, EventArgs e)
    {
        if (sender is Button button)
            await UiAnimationHelper.AnimateButtonPressAsync(button);

        if (_selectedCuisine == null)
        {
            await DisplayAlert("Error", "Cuisine information is missing.", "OK");
            return;
        }

        _selectedDish = await _dishController.PickRandomDishAsync(_selectedCuisine.Id);

        if (_selectedDish == null)
        {
            await DisplayAlert("Error", "No dishes available for this cuisine.", "OK");
            return;
        }

        DishResultLabel.Text = _selectedDish.Name;
        await PlayFeedbackAsync();
    }

    private async void OnContinueClicked(object? sender, EventArgs e)
    {
        if (sender is Button button)
            await UiAnimationHelper.AnimateButtonPressAsync(button);

        if (_selectedCuisine == null || _selectedDish == null)
        {
            await DisplayAlert("Notice", "Please pick a dish first.", "OK");
            return;
        }

        var cuisineJson = JsonSerializer.Serialize(_selectedCuisine);
        var dishJson = JsonSerializer.Serialize(_selectedDish);

        var encodedCuisineJson = Uri.EscapeDataString(cuisineJson);
        var encodedDishJson = Uri.EscapeDataString(dishJson);

        await Shell.Current.GoToAsync(
            $"{nameof(ResultPage)}?cuisineJson={encodedCuisineJson}&dishJson={encodedDishJson}");
    }

    private async void OnBackClicked(object? sender, EventArgs e)
    {
        if (sender is Button button)
            await UiAnimationHelper.AnimateButtonPressAsync(button);

        await Shell.Current.GoToAsync("..");
    }
}