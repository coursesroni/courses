namespace MindTraining.Domain.DTOs.Requests;

public record CreateTrainingSessionRequest(
    string Title,
    string? Description,
    TimeSpan Duration,
    int Order,
    IReadOnlyCollection<CreateMediaResourceRequest> Media);

