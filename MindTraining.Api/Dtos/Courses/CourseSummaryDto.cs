namespace MindTraining.Api.Dtos.Courses;

public record CourseSummaryDto(
    Guid Id,
    string Slug,
    string TitleHe,
    string DescriptionHe,
    string? ShortHe,
    string BodyHe,
    int DurationHours,
    bool IsCeu,
    int? CeuHours,
    decimal? Price,
    string? ThumbnailUrl,
    string? ThumbnailAltHe,
    string? VideoTrailerUrl,
    int OrderIndex,
    IReadOnlyCollection<CourseObjectiveDto> LearningObjectivesHe);

