using FluentValidation;
using MindTraining.Domain.DTOs.Requests;

namespace MindTraining.Application.Validators;

public class UpdateTrainingSessionRequestValidator : AbstractValidator<UpdateTrainingSessionRequest>
{
    public UpdateTrainingSessionRequestValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty();

        RuleFor(x => x.TrainingProgramId)
            .NotEmpty();

        RuleFor(x => x.Title)
            .NotEmpty()
            .MaximumLength(200);

        RuleFor(x => x.Description)
            .MaximumLength(2000)
            .When(x => !string.IsNullOrWhiteSpace(x.Description));

        RuleFor(x => x.Duration)
            .GreaterThan(TimeSpan.Zero)
            .LessThanOrEqualTo(TimeSpan.FromHours(6));

        RuleFor(x => x.Order)
            .GreaterThanOrEqualTo(0);
    }
}

