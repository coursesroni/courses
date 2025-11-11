using MindTraining.Domain.Common;
using MindTraining.Domain.Entities;

namespace MindTraining.Domain.Repositories;

public interface ITrainingProgramRepository
{
    Task<TrainingProgram?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<PagedResult<TrainingProgram>> SearchAsync(
        string? searchTerm,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default);

    Task AddAsync(TrainingProgram program, CancellationToken cancellationToken = default);

    void Update(TrainingProgram program);

    void Remove(TrainingProgram program);
}

