namespace MindTraining.Api.Dtos.Courses;

public record CourseDetailDto(
    Guid Id,
    string Slug,
    string TitleHe,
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
    IReadOnlyCollection<CourseObjectiveDto> LearningObjectivesHe,
    IReadOnlyCollection<TestimonialDto> Testimonials);

