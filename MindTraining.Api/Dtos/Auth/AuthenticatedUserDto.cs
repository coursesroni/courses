namespace MindTraining.Api.Dtos.Auth;

public record AuthenticatedUserDto(
    Guid Id,
    string? Email,
    string? UserName,
    string? DisplayName,
    string? AvatarUrl);


