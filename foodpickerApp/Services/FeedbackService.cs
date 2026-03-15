using Microsoft.Maui.Devices;

namespace foodpickerApp.Services;

public class FeedbackService : IFeedbackService
{
    public void VibrateShort()
    {
        try
        {
            Vibration.Default.Vibrate(TimeSpan.FromMilliseconds(50));
        }
        catch
        {
            // 某些设备或平台不支持震动，忽略即可
        }
    }
}