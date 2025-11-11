namespace MindTraining.Api.Dtos.PageSections;

public record PageSectionDto(
    Guid Id,
    string Slug,
    string PageKey,
    string SectionKey,
    string? TitleHe,
    string? SubtitleHe,
    string? BodyHe,
    string? MediaUrl,
    string? VideoUrl,
    string? ButtonTextHe,
    string? ButtonLink,
    string? JsonPayload,
    int OrderIndex,
    bool IsEnabled);

