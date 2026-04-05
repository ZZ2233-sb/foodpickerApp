using foodpickerApp.Controllers;
using foodpickerApp.Helpers;
using foodpickerApp.Models;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace foodpickerApp.Views;

public partial class ManageFoodPage : ContentPage
{
    private readonly ManageFoodController _manageFoodController;

    private Cuisine? _selectedCuisine;
    private Dish? _selectedDish;

    public ManageFoodPage(ManageFoodController manageFoodController)
    {
        InitializeComponent();
        _manageFoodController = manageFoodController;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await LoadCuisinesAsync();

        await UiAnimationHelper.AnimatePageEnterAsync(
            TitleLabel,
            CuisineCard,
            DishCard,
            BackButton);
    }

    private async Task LoadCuisinesAsync()
    {
        var cuisines = await _manageFoodController.GetAllCuisinesAsync();
        CuisineCollectionView.ItemsSource = cuisines;
    }

    private async Task LoadDishesAsync()
    {
        if (_selectedCuisine == null)
        {
            DishCollectionView.ItemsSource = null;
            DishSectionLabel.Text = "Manage Dishes";
            return;
        }

        DishSectionLabel.Text = $"Manage Dishes - {_selectedCuisine.Name}";
        var dishes = await _manageFoodController.GetDishesByCuisineIdAsync(_selectedCuisine.Id);
        DishCollectionView.ItemsSource = dishes;
    }

    private async void OnAddCuisineClicked(object? sender, EventArgs e)
    {
        if (sender is Button button)
            await UiAnimationHelper.AnimateButtonPressAsync(button);

        if (string.IsNullOrWhiteSpace(CuisineEntry.Text))
        {
            await DisplayAlert("Notice", "Please enter a cuisine name.", "OK");
            return;
        }

        await _manageFoodController.AddCuisineAsync(CuisineEntry.Text);
        CuisineEntry.Text = string.Empty;

        await LoadCuisinesAsync();
    }

    private async void OnDeleteCuisineClicked(object? sender, EventArgs e)
    {
        if (sender is Button button)
            await UiAnimationHelper.AnimateButtonPressAsync(button);

        if (_selectedCuisine == null)
        {
            await DisplayAlert("Notice", "Please select a cuisine first.", "OK");
            return;
        }

        bool confirm = await DisplayAlert(
            "Delete Cuisine",
            $"Delete cuisine '{_selectedCuisine.Name}'?",
            "Yes",
            "No");

        if (!confirm)
            return;

        await _manageFoodController.DeleteCuisineAsync(_selectedCuisine.Id);
        _selectedCuisine = null;
        _selectedDish = null;

        await LoadCuisinesAsync();
        await LoadDishesAsync();
    }

    private async void OnAddDishClicked(object? sender, EventArgs e)
    {
        if (sender is Button button)
            await UiAnimationHelper.AnimateButtonPressAsync(button);

        if (_selectedCuisine == null)
        {
            await DisplayAlert("Notice", "Please select a cuisine first.", "OK");
            return;
        }

        if (string.IsNullOrWhiteSpace(DishEntry.Text))
        {
            await DisplayAlert("Notice", "Please enter a dish name.", "OK");
            return;
        }

        await _manageFoodController.AddDishAsync(_selectedCuisine.Id, DishEntry.Text);
        DishEntry.Text = string.Empty;

        await LoadDishesAsync();
    }

    private async void OnDeleteDishClicked(object? sender, EventArgs e)
    {
        if (sender is Button button)
            await UiAnimationHelper.AnimateButtonPressAsync(button);

        if (_selectedDish == null)
        {
            await DisplayAlert("Notice", "Please select a dish first.", "OK");
            return;
        }

        bool confirm = await DisplayAlert(
            "Delete Dish",
            $"Delete dish '{_selectedDish.Name}'?",
            "Yes",
            "No");

        if (!confirm)
            return;

        await _manageFoodController.DeleteDishAsync(_selectedDish.Id);
        _selectedDish = null;

        await LoadDishesAsync();
    }

    private async void OnCuisineSelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        _selectedCuisine = e.CurrentSelection.FirstOrDefault() as Cuisine;
        _selectedDish = null;
        await LoadDishesAsync();
    }

    private void OnDishSelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        _selectedDish = e.CurrentSelection.FirstOrDefault() as Dish;
    }

    private async void OnBackToHomeClicked(object? sender, EventArgs e)
    {
        if (sender is Button button)
            await UiAnimationHelper.AnimateButtonPressAsync(button);

        await Shell.Current.GoToAsync("//HomePage");
    }
}