using MindTraining.Domain.Common;
using MindTraining.Domain.DTOs;
using MindTraining.Domain.DTOs.Requests;

namespace MindTraining.Application.Interfaces;

public interface ITrainingProgramService
{
    Task<Result<TrainingProgramDto>> CreateAsync(
        CreateTrainingProgramRequest request,
        CancellationToken cancellationToken = default);

    Task<Result<TrainingProgramDto>> UpdateAsync(
        UpdateTrainingProgramRequest request,
        CancellationToken cancellationToken = default);

    Task<Result> DeleteAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<Result<TrainingProgramDto>> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<PagedResult<TrainingProgramDto>> SearchAsync(
        string? searchTerm,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default);
}

