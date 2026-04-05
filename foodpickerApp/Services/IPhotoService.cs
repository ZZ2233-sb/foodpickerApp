namespace foodpickerApp.Services;

public interface IPhotoService
{
    Task<string?> CaptureOrPickPhotoAsync();
}