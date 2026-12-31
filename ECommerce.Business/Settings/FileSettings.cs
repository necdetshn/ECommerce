namespace ECommerce.Business.Settings;

public class FileSettings
{
    public string RootPath { get; set; } = null!;
    public int MaxImageSizeMB { get; set; }
    public string[] AllowedImageExtensions { get; set; } = [];
}