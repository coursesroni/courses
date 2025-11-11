namespace MindTraining.Api.Dtos.Auth;

public record LoginResponseDto(
    string AccessToken,
    DateTime ExpiresAt,
    int ExpiresIn,
    string? RefreshToken,
    AuthenticatedUserDto User,
    IReadOnlyCollection<string> Roles);


