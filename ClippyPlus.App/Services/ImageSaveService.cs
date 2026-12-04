using System.Diagnostics;
using Avalonia.Controls;
using Avalonia.Platform.Storage;

namespace ClippyPlus.App.Services;

public sealed class ImageSaveService(SettingsStore settingsStore, Func<AppSettings> getSettings)
{
    public async Task SavePngAsync(Window owner, byte[] pngBytes)
    {
        var storage = owner.StorageProvider;
        var savedFolder = getSettings().LastImageSaveFolder;
        using var startFolder = (savedFolder is not null && Directory.Exists(savedFolder)
            ? await storage.TryGetFolderFromPathAsync(savedFolder)
            : null) ?? await storage.TryGetWellKnownFolderAsync(WellKnownFolder.Pictures);

        using var file = await storage.SaveFilePickerAsync(new FilePickerSaveOptions
        {
            Title = LocalizationService.T("Image.Save"),
            SuggestedStartLocation = startFolder,
            SuggestedFileName = $"ClippyPlus-{DateTime.Now:yyyy-MM-dd_HH-mm-ss}.png",
            DefaultExtension = "png",
            FileTypeChoices = [FilePickerFileTypes.ImagePng],
            ShowOverwritePrompt = true,
        });
        if (file is null)
        {
            return;
        }

        await using (var stream = await file.OpenWriteAsync())
        {
            await stream.WriteAsync(pngBytes);
        }

        if (Path.GetDirectoryName(file.TryGetLocalPath()) is { Length: > 0 } folder)
        {
            RememberFolder(folder);
        }
    }

    private void RememberFolder(string folder)
    {
        var settings = getSettings();
        var previousFolder = settings.LastImageSaveFolder;
        if (previousFolder == folder)
        {
            return;
        }

        settings.LastImageSaveFolder = folder;
        try
        {
            settingsStore.Save(settings);
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException)
        {
            settings.LastImageSaveFolder = previousFolder;
            Trace.TraceError("Unable to remember the image save folder: {0}", error);
        }
    }
}
