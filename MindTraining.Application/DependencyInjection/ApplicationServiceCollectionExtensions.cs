using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using MindTraining.Application.Interfaces;
using MindTraining.Application.Services;

namespace MindTraining.Application.DependencyInjection;

public static class ApplicationServiceCollectionExtensions
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddAutoMapper(ApplicationAssemblyReference.Assembly);
        services.AddValidatorsFromAssembly(ApplicationAssemblyReference.Assembly);

        services.AddScoped<ITrainingProgramService, TrainingProgramService>();

        return services;
    }
}

