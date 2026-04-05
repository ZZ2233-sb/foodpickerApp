using Microsoft.Maui.Media;
using Microsoft.Maui.Storage;

namespace foodpickerApp.Services;

public class PhotoService : IPhotoService
{
    public async Task<string?> CaptureOrPickPhotoAsync()
    {
        string action = await MainThread.InvokeOnMainThreadAsync(async () =>
            await Shell.Current.DisplayActionSheet(
                "Add Photo",
                "Cancel",
                null,
                "Take Photo",
                "Choose from Device"));

        if (action == "Cancel" || string.IsNullOrWhiteSpace(action))
            return null;

        FileResult? file = null;

        try
        {
            if (action == "Take Photo")
            {
                if (!MediaPicker.Default.IsCaptureSupported)
                {
                    await Shell.Current.DisplayAlert(
                        "Camera Unavailable",
                        "This device or emulator does not support taking photos. Please use 'Choose from Device' instead.",
                        "OK");
                    return null;
                }

                file = await MediaPicker.Default.CapturePhotoAsync(
                    new MediaPickerOptions
                    {
                        Title = "Take a food photo"
                    });
            }
            else if (action == "Choose from Device")
            {
                file = await FilePicker.Default.PickAsync(
                    new PickOptions
                    {
                        PickerTitle = "Choose a food photo",
                        FileTypes = FilePickerFileType.Images
                    });
            }

            if (file == null)
                return null;

            string photosFolder = Path.Combine(FileSystem.AppDataDirectory, "photos");
            Directory.CreateDirectory(photosFolder);

            string extension = Path.GetExtension(file.FileName);
            if (string.IsNullOrWhiteSpace(extension))
                extension = ".jpg";

            string finalFileName = $"{Guid.NewGuid()}{extension}";
            string finalPath = Path.Combine(photosFolder, finalFileName);

            using var sourceStream = await file.OpenReadAsync();
            using var destinationStream = File.Create(finalPath);
            await sourceStream.CopyToAsync(destinationStream);

            return finalPath;
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlert(
                "Photo Error",
                ex.Message,
                "OK");

            return null;
        }
    }
}