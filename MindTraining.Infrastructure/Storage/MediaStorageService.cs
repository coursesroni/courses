using System;
using System.Collections.Generic;
using System.IO;

using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MindTraining.Application.Interfaces;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats.Jpeg;

namespace MindTraining.Infrastructure.Storage;

public class MediaStorageService : IMediaStorageService
{
    private static readonly HashSet<string> ImageExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".jpg", ".jpeg", ".png", ".gif", ".bmp", ".webp"
    };

    private readonly StorageOptions _options;
    private readonly ILogger<MediaStorageService> _logger;

    public MediaStorageService(IOptions<StorageOptions> options, ILogger<MediaStorageService> logger)
    {
        _options = options.Value;
        _logger = logger;
    }

    public async Task<string> SaveAsync(Stream content, string fileName, CancellationToken cancellationToken = default)
    {
        Directory.CreateDirectory(_options.MediaRoot);

        var extension = Path.GetExtension(fileName);
        var safeFileName = $"{Path.GetFileNameWithoutExtension(fileName)}_{Guid.NewGuid():N}{extension}";
        safeFileName = string.Concat(safeFileName.Split(Path.GetInvalidFileNameChars(), StringSplitOptions.RemoveEmptyEntries));

        var fullPath = Path.Combine(_options.MediaRoot, safeFileName);

        content.Position = 0;

        if (ImageExtensions.Contains(extension))
        {
            using var image = await Image.LoadAsync(content, cancellationToken);
            await image.SaveAsync(fullPath, new JpegEncoder(), cancellationToken);
        }
        else
        {
            using var fileStream = File.Create(fullPath);
            await content.CopyToAsync(fileStream, cancellationToken);
        }

        _logger.LogInformation("Saved media file to {Path}", fullPath);
        return fullPath;
    }

    public Task DeleteAsync(string filePath, CancellationToken cancellationToken = default)
    {
        if (!string.IsNullOrWhiteSpace(filePath) && File.Exists(filePath))
        {
            File.Delete(filePath);
            _logger.LogInformation("Deleted media file at {Path}", filePath);
        }

        return Task.CompletedTask;
    }
}

