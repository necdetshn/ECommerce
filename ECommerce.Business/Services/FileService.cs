using ECommerce.Business.Results;
using ECommerce.DataAccess.Interfaces.Repositories;
using Microsoft.AspNetCore.Http;

namespace ECommerce.Business.Services;

public class FileService : BaseService
{
    private const long MaxImageSize = 3 * 1024 * 1024;
    private static readonly string[] AllowedImageExtensions = [".jpg", ".jpeg", ".png", ".webp"];

    private readonly IFileRepository _fileRepository;
    public FileService(
        IFileRepository fileRepository,
        IUnitOfWork unitOfWork) 
        : base(unitOfWork)
    {
        _fileRepository = fileRepository;
    }

    private static async Task<Result> ValidateImageAsync(IFormFile? image, CancellationToken cancellationToken = default)
    {
        if (image == null || image.Length == 0)
            return Result.Failure("Dosya boş olamaz.");

        if (image.Length > MaxImageSize)
            return Result.Failure("Dosya boyutu 3 MB'ı geçemez.");

        var extension = Path.GetExtension(image.FileName).ToLowerInvariant();

        if (!AllowedImageExtensions.Contains(extension))
            return Result.Failure("Desteklenmeyen dosya uzantısı.");

        var isValidSignature = await HasValidImageSignatureAsync(image, extension, cancellationToken);
        if (!isValidSignature)
            return Result.Failure("Dosya içeriği uzantısıyla uyuşmuyor.");

        return Result.Success("Dosya kontrollerden geçti.");
    }

    // Dosya formatı kontrolü
    private static async Task<bool> HasValidImageSignatureAsync(IFormFile image, string extension, CancellationToken cancellationToken = default)
    {
        var header = new byte[14];

        await using var stream = image.OpenReadStream();

        var bytesRead = await stream.ReadAtLeastAsync(
            header,
            header.Length,
            throwOnEndOfStream: false,
            cancellationToken: cancellationToken);

        if (bytesRead < header.Length)
            return false;

        return extension switch
        {
            ".jpg" or ".jpeg" =>
                header.AsSpan().StartsWith(new byte[] { 0xFF, 0xD8, 0xFF }),

            ".png" =>
                header.AsSpan().StartsWith(new byte[]
                {
                0x89, 0x50, 0x4E, 0x47,
                0x0D, 0x0A, 0x1A, 0x0A
                }),

            ".webp" =>
                header.AsSpan(0, 4).SequenceEqual("RIFF"u8) &&
                header.AsSpan(8, 6).SequenceEqual("WEBPVP"u8),

            _ => false
        };
    }

    // Dosya Guid isimlendirme
    private static string GenerateFileName(string extension)
    {
        return $"{Guid.NewGuid():N}{extension}";
    }
}
