namespace MindTraining.Domain.DTOs.Requests;

public record UpdateTrainingSessionRequest(
    Guid Id,
    Guid TrainingProgramId,
    string Title,
    string? Description,
    TimeSpan Duration,
    int Order);

