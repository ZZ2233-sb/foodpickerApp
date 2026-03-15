using foodpickerApp.Controllers;
using foodpickerApp.Helpers;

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

        var history = await _historyController.GetHistoryAsync();
        HistoryCollectionView.ItemsSource = history;

        await UiAnimationHelper.AnimatePageEnterAsync(
            TitleLabel,
            HistoryInfoCard,
            HistoryCollectionView,
            BackButton);

        if (history == null || history.Count == 0)
        {
            await DisplayAlert("No History", "There are no saved records yet.", "OK");
        }
    }

    private async void OnBackToHomeClicked(object? sender, EventArgs e)
    {
        if (sender is Button button)
            await UiAnimationHelper.AnimateButtonPressAsync(button);

        await Shell.Current.GoToAsync("//HomePage");
    }
}