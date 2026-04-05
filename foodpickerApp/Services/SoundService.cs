using Plugin.Maui.Audio;

namespace foodpickerApp.Services;

public class SoundService : ISoundService
{
    private readonly IAudioManager _audioManager;

    public SoundService(IAudioManager audioManager)
    {
        _audioManager = audioManager;
    }

    public async Task PlaySuccessSoundAsync()
    {
        try
        {
            using var stream = await FileSystem.OpenAppPackageFileAsync("success.mp3");
            var player = _audioManager.CreatePlayer(stream);
            player.Play();
        }
        catch
        {
            // 如果音频播放失败，不让整个 App 崩掉
        }
    }
}