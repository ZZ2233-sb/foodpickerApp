using System.Text.Json;
using foodpickerApp.Controllers;
using foodpickerApp.Helpers;
using foodpickerApp.Models;

namespace foodpickerApp.Views;

public partial class CuisinePickerPage : ContentPage
{
    private readonly CuisineController _cuisineController;
    private Cuisine? _selectedCuisine;

    public CuisinePickerPage(CuisineController cuisineController)
    {
        InitializeComponent();
        _cuisineController = cuisineController;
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