namespace OrganizePages;

/// <summary>
/// Holds a PDF file that is picked from the device.
/// </summary>
internal sealed class PdfFileData
{
    public string FileName { get; init; } = string.Empty;
    public Stream? Stream { get; init; }
}

/// <summary>
/// Picks PDF files and saves PDF streams.
/// </summary>
internal static class FileService
{
    /// <summary>
    /// Opens the file picker to select a PDF file.
    /// </summary>
    public static async Task<PdfFileData?> OpenFile(string extension)
    {
        FilePickerFileType pdfFileType = new(new Dictionary<DevicePlatform, IEnumerable<string>>
        {
            { DevicePlatform.iOS, new[] { "public.pdf" } },
            { DevicePlatform.Android, new[] { "application/pdf" } },
            { DevicePlatform.WinUI, new[] { extension } },
            { DevicePlatform.MacCatalyst, new[] { extension } },
        });

        FileResult? result = await FilePicker.Default.PickAsync(new PickOptions
        {
            PickerTitle = "Please select a PDF file",
            FileTypes = pdfFileType,
        });
        if (result == null)
            return null;

        return new PdfFileData { FileName = result.FileName, Stream = await result.OpenReadAsync() };
    }

    /// <summary>
    /// Saves the stream as a file in the app's cache folder and opens the share sheet so that
    /// the user can store it in a location of their choice. Returns the path of the saved file.
    /// </summary>
    public static async Task<string?> SaveAsAsync(string fileName, Stream stream)
    {
        string filePath = Path.Combine(FileSystem.CacheDirectory, fileName);
        using (FileStream fileStream = File.Create(filePath))
        {
            await stream.CopyToAsync(fileStream);
        }

        await Share.Default.RequestAsync(new ShareFileRequest
        {
            Title = fileName,
            File = new ShareFile(filePath),
        });
        return filePath;
    }
}
