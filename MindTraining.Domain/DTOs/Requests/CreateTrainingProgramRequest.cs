using MindTraining.Domain.Enums;

namespace MindTraining.Domain.DTOs.Requests;

public record CreateTrainingProgramRequest(
    string Name,
    string? Description,
    TrainingIntensity Intensity,
    IReadOnlyCollection<CreateTrainingSessionRequest> Sessions);

