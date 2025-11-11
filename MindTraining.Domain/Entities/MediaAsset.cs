namespace MindTraining.Domain.Entities;

public class MediaAsset : BaseEntity
{
    private MediaAsset()
    {
        // EF Core
    }

    public MediaAsset(
        string fileName,
        string url,
        string contentType,
        long sizeBytes,
        string? altHe,
        int? width,
        int? height,
        string slug)
    {
        FileName = fileName;
        Url = url;
        ContentType = contentType;
        SizeBytes = sizeBytes;
        AltHe = altHe;
        Width = width;
        Height = height;
        Slug = slug;
    }

    public string FileName { get; set; } = string.Empty;

    public string Url { get; set; } = string.Empty;

    public string ContentType { get; set; } = string.Empty;

    public long SizeBytes { get; set; }

    public string? AltHe { get; set; }

    public int? Width { get; set; }

    public int? Height { get; set; }
}

