using FluentValidation;
using MindTraining.Domain.DTOs.Requests;

namespace MindTraining.Application.Validators;

public class CreateTrainingProgramRequestValidator : AbstractValidator<CreateTrainingProgramRequest>
{
    public CreateTrainingProgramRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(200);

        RuleFor(x => x.Description)
            .MaximumLength(2000)
            .When(x => !string.IsNullOrWhiteSpace(x.Description));

        RuleFor(x => x.Sessions)
            .NotNull()
            .WithMessage("At least one session is required.")
            .Must(x => x.Count > 0)
            .WithMessage("At least one session is required.");

        RuleForEach(x => x.Sessions)
            .SetValidator(new CreateTrainingSessionRequestValidator());
    }
}

