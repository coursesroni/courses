namespace MindTraining.Api.Dtos.TrainingCohorts;

public record TrainingCohortDto(
    Guid Id,
    string Slug,
    string TitleHe,
    string DescriptionHe,
    DateOnly StartDate,
    DateOnly EndDate,
    DayOfWeek MeetingDayOfWeek,
    TimeOnly MeetingStartTimeUtc,
    TimeOnly MeetingEndTimeUtc,
    decimal PriceTierFull,
    decimal PriceTierHalf,
    decimal PriceTierRecordings,
    string? SignupFormUrl,
    string? DiscordInviteUrl,
    string? BonusPdfUrl,
    int OrderIndex,
    bool IsEnabled);

