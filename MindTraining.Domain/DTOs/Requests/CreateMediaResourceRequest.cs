using MindTraining.Domain.Enums;

namespace MindTraining.Domain.DTOs.Requests;

public record CreateMediaResourceRequest(MediaType Type, string Url, string? Caption);

