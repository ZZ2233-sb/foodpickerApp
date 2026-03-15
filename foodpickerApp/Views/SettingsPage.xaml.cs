using foodpickerApp.Controllers;
using foodpickerApp.Helpers;
using foodpickerApp.Models;

namespace foodpickerApp.Views;

public partial class SettingsPage : ContentPage
{
    private readonly SettingsController _settingsController;

    public SettingsPage(SettingsController settingsController)
    {
        InitializeComponent();
        _settingsController = settingsController;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        var settings = await _settingsController.GetSettingsAsync();

        VibrationSwitch.IsToggled = settings.EnableVibration;
        SoundSwitch.IsToggled = settings.EnableSound;

        await UiAnimationHelper.AnimatePageEnterAsync(
            TitleLabel,
            SettingsCard,
            SaveButton,
            BackButton);
    }

    private async void OnSaveSettingsClicked(object? sender, EventArgs e)
    {
        if (sender is Button button)
            await UiAnimationHelper.AnimateButtonPressAsync(button);

        var settings = new AppSettings
        {
            EnableVibration = VibrationSwitch.IsToggled,
            EnableSound = SoundSwitch.IsToggled
        };

        await _settingsController.SaveSettingsAsync(settings);

        await DisplayAlert("Saved", "Settings have been saved.", "OK");
    }

    private async void OnBackToHomeClicked(object? sender, EventArgs e)
    {
        if (sender is Button button)
            await UiAnimationHelper.AnimateButtonPressAsync(button);

        await Shell.Current.GoToAsync("//HomePage");
    }
}