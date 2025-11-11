namespace MindTraining.Domain.DTOs;

public record TrainingSessionDto(
    Guid Id,
    string Title,
    string? Description,
    TimeSpan Duration,
    int Order,
    IReadOnlyCollection<MediaResourceDto> Media);

