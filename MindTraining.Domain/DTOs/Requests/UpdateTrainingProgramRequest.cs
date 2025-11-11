using MindTraining.Domain.Enums;

namespace MindTraining.Domain.DTOs.Requests;

public record UpdateTrainingProgramRequest(
    Guid Id,
    string Name,
    string? Description,
    TrainingIntensity Intensity);

