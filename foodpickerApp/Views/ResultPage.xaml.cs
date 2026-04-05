using System.Text.Json;
using foodpickerApp.Controllers;
using foodpickerApp.Helpers;
using foodpickerApp.Models;
using foodpickerApp.Services;
using Microsoft.Maui.ApplicationModel;

namespace foodpickerApp.Views;

[QueryProperty(nameof(CuisineJson), "cuisineJson")]
[QueryProperty(nameof(DishJson), "dishJson")]
public partial class ResultPage : ContentPage
{
    private readonly ResultController _resultController;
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

    public string DishJson
    {
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                return;

            var json = Uri.UnescapeDataString(value);
            _selectedDish = JsonSerializer.Deserialize<Dish>(json);

            if (_selectedDish != null)
            {
                DishNameLabel.Text = _selectedDish.Name;
            }
        }
    }

    public ResultPage(
        ResultController resultController,
        ISettingsService settingsService,
        IFeedbackService feedbackService,
        ISoundService soundService)
    {
        InitializeComponent();
        _resultController = resultController;
        _settingsService = settingsService;
        _feedbackService = feedbackService;
        _soundService = soundService;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await UiAnimationHelper.AnimatePageEnterAsync(
            TitleLabel,
            ResultCard,
            MapCard,
            MapsButton,
            SaveButton,
            AgainButton,
            HomeButton);
    }

    private async Task PlayFeedbackAsync()
    {
        var settings = await _settingsService.GetSettingsAsync();

        if (settings.EnableVibration)
            _feedbackService.VibrateShort();

        if (settings.EnableSound)
            await _soundService.PlaySuccessSoundAsync();
    }

    private async void OnOpenInMapsClicked(object? sender, EventArgs e)
    {
        if (sender is Button button)
            await UiAnimationHelper.AnimateButtonPressAsync(button);

        if (_selectedDish == null)
        {
            await DisplayAlert("Error", "No dish selected.", "OK");
            return;
        }

        await PlayFeedbackAsync();

        string choice = await DisplayActionSheet(
            "Map Search Option",
            "Cancel",
            null,
            "Use Current Location",
            "Search Without Location");

        if (choice == "Cancel" || string.IsNullOrWhiteSpace(choice))
            return;

        if (choice == "Search Without Location")
        {
            await _resultController.OpenDishSearchInMapsAsync(_selectedDish.Name);
            return;
        }

        bool openedWithLocation =
            await _resultController.TryOpenDishSearchInMapsWithLocationAsync(_selectedDish.Name);

        if (!openedWithLocation)
        {
            bool fallback = await DisplayAlert(
                "Location Unavailable",
                "The app couldn't get your current location. Do you want to search without location instead?",
                "Yes",
                "No");

            if (fallback)
            {
                await _resultController.OpenDishSearchInMapsAsync(_selectedDish.Name);
            }
        }
    }

    private async void OnSaveToHistoryClicked(object? sender, EventArgs e)
    {
        if (sender is Button button)
            await UiAnimationHelper.AnimateButtonPressAsync(button);

        if (_selectedCuisine == null || _selectedDish == null)
        {
            await DisplayAlert("Error", "Missing cuisine or dish information.", "OK");
            return;
        }

        await _resultController.SaveHistoryAsync(_selectedCuisine.Name, _selectedDish.Name);
        await PlayFeedbackAsync();

        await DisplayAlert("Saved", "Your result has been saved to history.", "OK");
    }

    private async void OnPickAgainClicked(object? sender, EventArgs e)
    {
        if (sender is Button button)
            await UiAnimationHelper.AnimateButtonPressAsync(button);

        await PlayFeedbackAsync();
        await Shell.Current.GoToAsync(nameof(CuisinePickerPage));
    }

    private async void OnBackToHomeClicked(object? sender, EventArgs e)
    {
        if (sender is Button button)
            await UiAnimationHelper.AnimateButtonPressAsync(button);

        await PlayFeedbackAsync();
        await Shell.Current.GoToAsync("//HomePage");
    }
}