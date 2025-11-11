using System.Linq;

using Microsoft.EntityFrameworkCore;
using MindTraining.Domain.Common;
using MindTraining.Domain.Entities;
using MindTraining.Domain.Repositories;
using MindTraining.Infrastructure.Persistence;

namespace MindTraining.Infrastructure.Repositories;

public class TrainingProgramRepository : ITrainingProgramRepository
{
    private readonly AppDbContext _context;

    public TrainingProgramRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(TrainingProgram program, CancellationToken cancellationToken = default)
    {
        await _context.TrainingPrograms.AddAsync(program, cancellationToken);
    }

    public async Task<TrainingProgram?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.TrainingPrograms
            .Include(x => x.Sessions)
            .ThenInclude(x => x.Media)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public void Remove(TrainingProgram program)
    {
        _context.TrainingPrograms.Remove(program);
    }

    public async Task<PagedResult<TrainingProgram>> SearchAsync(
        string? searchTerm,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var query = _context.TrainingPrograms
            .Include(x => x.Sessions)
            .ThenInclude(x => x.Media)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var term = $"%{searchTerm.Trim()}%";
            query = query.Where(x =>
                EF.Functions.Like(x.Name, term) ||
                (x.Description != null && EF.Functions.Like(x.Description, term)));
        }

        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderByDescending(x => x.CreatedOn)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<TrainingProgram>(items, totalCount, pageNumber, pageSize);
    }

    public void Update(TrainingProgram program)
    {
        _context.TrainingPrograms.Update(program);
    }
}

