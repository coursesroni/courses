using MindTraining.Domain.Enums;

namespace MindTraining.Domain.Entities;

public class MediaResource : BaseEntity
{
    private MediaResource()
    {
        // Required by EF Core
    }

    public MediaResource(MediaType type, string url, string? caption = null)
    {
        Type = type;
        Url = url;
        Caption = caption;
    }

    public MediaType Type { get; private set; }

    public string Url { get; private set; } = string.Empty;

    public string? Caption { get; private set; }

    public Guid TrainingSessionId { get; private set; }

    public void UpdateUrl(string url)
    {
        if (string.IsNullOrWhiteSpace(url))
        {
            throw new ArgumentException("Media URL must not be empty.", nameof(url));
        }

        Url = url;
        MarkUpdated();
    }

    public void UpdateCaption(string? caption)
    {
        Caption = caption;
        MarkUpdated();
    }
}

