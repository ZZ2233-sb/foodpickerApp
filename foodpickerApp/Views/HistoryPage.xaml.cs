using foodpickerApp.Controllers;
using foodpickerApp.Helpers;
using foodpickerApp.Models;

namespace foodpickerApp.Views;

public partial class HistoryPage : ContentPage
{
    private readonly HistoryController _historyController;

    public HistoryPage(HistoryController historyController)
    {
        InitializeComponent();
        _historyController = historyController;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadHistoryAsync();

        await UiAnimationHelper.AnimatePageEnterAsync(
            TitleLabel,
            HistoryInfoCard,
            HistoryCollectionView,
            BackButton);
    }

    private async Task LoadHistoryAsync()
    {
        var history = await _historyController.GetHistoryAsync();

        var viewModels = history
            .OrderByDescending(x => x.SelectedAt)
            .Select(x => new HistoryItemViewModel
            {
                Id = x.Id,
                CuisineName = x.CuisineName,
                DishName = x.DishName,
                SelectedAt = x.SelectedAt,
                ImagePath = x.ImagePath
            })
            .ToList();

        HistoryCollectionView.ItemsSource = viewModels;
        EmptyStateLabel.IsVisible = viewModels.Count == 0;
    }

    private async void OnOpenInMapsClicked(object? sender, EventArgs e)
    {
        if (sender is not Button button)
        {
            await DisplayAlert("Error", "Button event source is invalid.", "OK");
            return;
        }

        await UiAnimationHelper.AnimateButtonPressAsync(button);

        if (button.CommandParameter is not string dishName ||
            string.IsNullOrWhiteSpace(dishName))
        {
            await DisplayAlert("Error", "Dish information is missing.", "OK");
            return;
        }

        await _historyController.OpenHistoryInMapsAsync(dishName);
    }

    private async void OnDeleteClicked(object? sender, EventArgs e)
    {
        if (sender is not Button button)
        {
            await DisplayAlert("Error", "Button event source is invalid.", "OK");
            return;
        }

        await UiAnimationHelper.AnimateButtonPressAsync(button);

        if (button.CommandParameter == null ||
            !int.TryParse(button.CommandParameter.ToString(), out int historyId))
        {
            await DisplayAlert("Error", "History record ID is invalid.", "OK");
            return;
        }

        bool confirm = await DisplayAlert(
            "Delete Record",
            "Are you sure you want to delete this history record?",
            "Yes",
            "No");

        if (!confirm)
            return;

        await _historyController.DeleteHistoryAsync(historyId);
        await LoadHistoryAsync();
    }

    private async void OnAddPhotoClicked(object? sender, EventArgs e)
    {
        if (sender is not Button button)
        {
            await DisplayAlert("Error", "Button event source is invalid.", "OK");
            return;
        }

        await UiAnimationHelper.AnimateButtonPressAsync(button);

        if (button.CommandParameter == null ||
            !int.TryParse(button.CommandParameter.ToString(), out int historyId))
        {
            await DisplayAlert("Error", "History record ID is invalid.", "OK");
            return;
        }

        string? imagePath = await _historyController.CaptureOrPickPhotoAsync();

        if (string.IsNullOrWhiteSpace(imagePath))
            return;

        await _historyController.UpdateHistoryImageAsync(historyId, imagePath);

        await DisplayAlert("Photo Saved", "The photo has been attached to this history record.", "OK");

        await LoadHistoryAsync();
    }

    private async void OnBackToHomeClicked(object? sender, EventArgs e)
    {
        if (sender is Button button)
            await UiAnimationHelper.AnimateButtonPressAsync(button);

        await Shell.Current.GoToAsync("//HomePage");
    }
}