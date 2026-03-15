namespace foodpickerApp.Helpers;

public static class UiAnimationHelper
{
    public static async Task AnimateButtonPressAsync(Button button)
    {
        await button.ScaleTo(1.05, 90, Easing.CubicOut);
        await button.ScaleTo(1.0, 90, Easing.CubicIn);
    }

    public static async Task AnimatePageEnterAsync(params VisualElement[] elements)
    {
        foreach (var element in elements)
        {
            element.Opacity = 0;
            element.TranslationY = 24;
        }

        foreach (var element in elements)
        {
            await Task.WhenAll(
                element.FadeTo(1, 220, Easing.CubicOut),
                element.TranslateTo(0, 0, 220, Easing.CubicOut)
            );
        }
    }
}