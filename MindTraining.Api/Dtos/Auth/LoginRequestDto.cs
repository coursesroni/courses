using System.ComponentModel.DataAnnotations;

namespace MindTraining.Api.Dtos.Auth;

public record LoginRequestDto(
    [Required, EmailAddress] string Email,
    [Required] string Password);


