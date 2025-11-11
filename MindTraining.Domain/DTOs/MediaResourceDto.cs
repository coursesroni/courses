using MindTraining.Domain.Enums;

namespace MindTraining.Domain.DTOs;

public record MediaResourceDto(Guid Id, MediaType Type, string Url, string? Caption);

