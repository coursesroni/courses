using FluentValidation;
using MindTraining.Domain.DTOs.Requests;

namespace MindTraining.Application.Validators;

public class CreateMediaResourceRequestValidator : AbstractValidator<CreateMediaResourceRequest>
{
    private static readonly string[] AllowedSchemes = ["http", "https"];

    public CreateMediaResourceRequestValidator()
    {
        RuleFor(x => x.Url)
            .NotEmpty()
            .Must(BeAValidUrl)
            .WithMessage("Media URL must be a valid absolute URL (http or https).");

        RuleFor(x => x.Caption)
            .MaximumLength(500)
            .When(x => !string.IsNullOrWhiteSpace(x.Caption));
    }

    private static bool BeAValidUrl(string url)
        => Uri.TryCreate(url, UriKind.Absolute, out var result) &&
           AllowedSchemes.Contains(result.Scheme, StringComparer.OrdinalIgnoreCase);
}

