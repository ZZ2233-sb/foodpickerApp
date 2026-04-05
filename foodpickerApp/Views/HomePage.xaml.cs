using foodpickerApp.Helpers;

namespace foodpickerApp.Views;

public partial class HomePage : ContentPage
{
    public HomePage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await UiAnimationHelper.AnimatePageEnterAsync(
            TitleLabel,
            IntroCard,
            StartButton,
            ManageFoodButton,
            HistoryButton,
            SettingsButton);
    }

    private async void OnStartPickingClicked(object? sender, EventArgs e)
    {
        if (sender is Button button)
            await UiAnimationHelper.AnimateButtonPressAsync(button);

        await Shell.Current.GoToAsync(nameof(CuisinePickerPage));
    }

    private async void OnManageFoodClicked(object? sender, EventArgs e)
    {
        if (sender is Button button)
            await UiAnimationHelper.AnimateButtonPressAsync(button);

        await Shell.Current.GoToAsync(nameof(ManageFoodPage));
    }

    private async void OnViewHistoryClicked(object? sender, EventArgs e)
    {
        if (sender is Button button)
            await UiAnimationHelper.AnimateButtonPressAsync(button);

        await Shell.Current.GoToAsync(nameof(HistoryPage));
    }

    private async void OnSettingsClicked(object? sender, EventArgs e)
    {
        if (sender is Button button)
            await UiAnimationHelper.AnimateButtonPressAsync(button);

        await Shell.Current.GoToAsync(nameof(SettingsPage));
    }
}