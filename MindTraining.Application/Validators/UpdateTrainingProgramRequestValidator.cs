using FluentValidation;
using MindTraining.Domain.DTOs.Requests;

namespace MindTraining.Application.Validators;

public class UpdateTrainingProgramRequestValidator : AbstractValidator<UpdateTrainingProgramRequest>
{
    public UpdateTrainingProgramRequestValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty();

        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(200);

        RuleFor(x => x.Description)
            .MaximumLength(2000)
            .When(x => !string.IsNullOrWhiteSpace(x.Description));
    }
}

