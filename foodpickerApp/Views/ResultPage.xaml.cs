using System.Text.Json;
using foodpickerApp.Controllers;
using foodpickerApp.Helpers;
using foodpickerApp.Models;
using foodpickerApp.Services;

namespace foodpickerApp.Views;

[QueryProperty(nameof(CuisineJson), "cuisineJson")]
[QueryProperty(nameof(DishJson), "dishJson")]
public partial class ResultPage : ContentPage
{
    private readonly ResultController _resultController;
    private readonly ISettingsService _settingsService;
    private readonly IFeedbackService _feedbackService;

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
        IFeedbackService feedbackService)
    {
        InitializeComponent();
        _resultController = resultController;
        _settingsService = settingsService;
        _feedbackService = feedbackService;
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

    private async Task TryVibrateAsync()
    {
        var settings = await _settingsService.GetSettingsAsync();

        if (settings.EnableVibration)
        {
            _feedbackService.VibrateShort();
        }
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

        await TryVibrateAsync();
        await _resultController.OpenDishSearchInMapsAsync(_selectedDish.Name);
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

        await TryVibrateAsync();
        await _resultController.SaveHistoryAsync(_selectedCuisine.Name, _selectedDish.Name);

        await DisplayAlert("Saved", "Your result has been saved to history.", "OK");
    }

    private async void OnPickAgainClicked(object? sender, EventArgs e)
    {
        if (sender is Button button)
            await UiAnimationHelper.AnimateButtonPressAsync(button);

        await TryVibrateAsync();
        await Shell.Current.GoToAsync(nameof(CuisinePickerPage));
    }

    private async void OnBackToHomeClicked(object? sender, EventArgs e)
    {
        if (sender is Button button)
            await UiAnimationHelper.AnimateButtonPressAsync(button);

        await TryVibrateAsync();
        await Shell.Current.GoToAsync("//HomePage");
    }
}