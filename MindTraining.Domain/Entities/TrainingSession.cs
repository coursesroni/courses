using MindTraining.Domain.Enums;

namespace MindTraining.Domain.Entities;

public class TrainingSession : BaseEntity
{
    private readonly List<MediaResource> _media = new();

    private TrainingSession()
    {
        // EF Core requirement
    }

    public TrainingSession(Guid trainingProgramId, string title, TimeSpan duration, int order, string? description = null)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("Session title must not be empty.", nameof(title));
        }

        TrainingProgramId = trainingProgramId;
        Title = title.Trim();
        Duration = duration <= TimeSpan.Zero ? TimeSpan.FromMinutes(5) : duration;
        Order = order < 0 ? 0 : order;
        Description = description?.Trim();
    }

    public Guid TrainingProgramId { get; private set; }

    public string Title { get; private set; } = string.Empty;

    public string? Description { get; private set; }

    public TimeSpan Duration { get; private set; }

    public int Order { get; private set; }

    public IReadOnlyCollection<MediaResource> Media => _media.AsReadOnly();

    public void UpdateDetails(string title, string? description, TimeSpan duration, int order)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("Session title must not be empty.", nameof(title));
        }

        Title = title.Trim();
        Description = description?.Trim();
        Duration = duration <= TimeSpan.Zero ? TimeSpan.FromMinutes(5) : duration;
        Order = order < 0 ? 0 : order;
        MarkUpdated();
    }

    public MediaResource AddMedia(MediaType type, string url, string? caption = null)
    {
        var resource = new MediaResource(type, url, caption);
        _media.Add(resource);
        MarkUpdated();
        return resource;
    }

    public void RemoveMedia(Guid mediaId)
    {
        var media = _media.FirstOrDefault(x => x.Id == mediaId);
        if (media is null)
        {
            return;
        }

        _media.Remove(media);
        MarkUpdated();
    }
}

