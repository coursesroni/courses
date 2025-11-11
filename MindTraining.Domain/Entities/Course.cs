using System.Linq;

namespace MindTraining.Domain.Entities;

public class Course : BaseEntity
{
    private readonly List<CourseObjective> _learningObjectives = new();

    private Course()
    {
        // EF Core
    }

    public Course(
        string titleHe,
        string slug,
        string shortHe,
        string bodyHe,
        int durationHours,
        bool isCeu,
        int? ceuHours,
        decimal? price,
        string? thumbnailUrl,
        string? videoTrailerUrl)
    {
        TitleHe = titleHe;
        ShortHe = shortHe;
        BodyHe = bodyHe;
        DurationHours = durationHours;
        IsCEU = isCeu;
        CEUHours = ceuHours;
        Price = price;
        ThumbnailUrl = thumbnailUrl;
        VideoTrailerUrl = videoTrailerUrl;
        Slug = slug;
    }

    public string TitleHe { get; set; } = string.Empty;

    public string ShortHe { get; set; } = string.Empty;

    public string BodyHe { get; set; } = string.Empty;

    public int DurationHours { get; set; }

    public bool IsCEU { get; set; }

    public int? CEUHours { get; set; }

    public decimal? Price { get; set; }

    public string? ThumbnailUrl { get; set; }
    public string ThumbnailAltHe { get; set; }

    public string? VideoTrailerUrl { get; set; }

    public IReadOnlyCollection<CourseObjective> LearningObjectives => _learningObjectives.AsReadOnly();

    public void UpdateDetails(
        string titleHe,
        string shortHe,
        string bodyHe,
        int durationHours,
        bool isCeu,
        int? ceuHours,
        decimal? price,
        string? thumbnailUrl,
        string? videoTrailerUrl)
    {
        TitleHe = titleHe;
        ShortHe = shortHe;
        BodyHe = bodyHe;
        DurationHours = durationHours;
        IsCEU = isCeu;
        CEUHours = ceuHours;
        Price = price;
        ThumbnailUrl = thumbnailUrl;
        VideoTrailerUrl = videoTrailerUrl;
        MarkUpdated();
    }

    public void UpdateSlug(string slug)
    {
        Slug = slug;
        MarkUpdated();
    }

    public void SetOrder(int orderIndex)
    {
        OrderIndex = orderIndex;
        MarkUpdated();
    }

    public void AddLearningObjective(string textHe, int orderIndex)
    {
        var objective = new CourseObjective(textHe, orderIndex, Id);
        _learningObjectives.Add(objective);
        MarkUpdated();
    }

    public void RemoveLearningObjective(Guid objectiveId)
    {
        var objective = _learningObjectives.FirstOrDefault(o => o.Id == objectiveId);
        if (objective is null)
        {
            return;
        }

        _learningObjectives.Remove(objective);
        MarkUpdated();
    }
}

