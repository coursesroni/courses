using MindTraining.Domain.Enums;

namespace MindTraining.Domain.DTOs;

public record TrainingProgramDto(
    Guid Id,
    string Name,
    string? Description,
    TrainingIntensity Intensity,
    IReadOnlyCollection<TrainingSessionDto> Sessions);

