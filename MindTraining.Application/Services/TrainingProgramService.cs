using System.Linq;

using AutoMapper;
using Microsoft.Extensions.Logging;
using MindTraining.Application.Interfaces;
using MindTraining.Domain.Abstractions;
using MindTraining.Domain.Common;
using MindTraining.Domain.DTOs;
using MindTraining.Domain.DTOs.Requests;
using MindTraining.Domain.Entities;
using MindTraining.Domain.Exceptions;
using MindTraining.Domain.Repositories;

namespace MindTraining.Application.Services;

public class TrainingProgramService : ITrainingProgramService
{
    private readonly IMapper _mapper;
    private readonly ITrainingProgramRepository _programRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<TrainingProgramService> _logger;

    public TrainingProgramService(
        IMapper mapper,
        ITrainingProgramRepository programRepository,
        IUnitOfWork unitOfWork,
        ILogger<TrainingProgramService> logger)
    {
        _mapper = mapper;
        _programRepository = programRepository;
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<Result<TrainingProgramDto>> CreateAsync(
        CreateTrainingProgramRequest request,
        CancellationToken cancellationToken = default)
    {
        var program = _mapper.Map<TrainingProgram>(request);

        await _programRepository.AddAsync(program, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Created training program {ProgramId}", program.Id);

        var dto = _mapper.Map<TrainingProgramDto>(program);
        return Result<TrainingProgramDto>.Success(dto);
    }

    public async Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var program = await _programRepository.GetByIdAsync(id, cancellationToken);
        if (program is null)
        {
            return Result.Failure($"Training program with id '{id}' was not found.");
        }

        _programRepository.Remove(program);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Deleted training program {ProgramId}", id);
        return Result.Success();
    }

    public async Task<Result<TrainingProgramDto>> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var program = await _programRepository.GetByIdAsync(id, cancellationToken);
        if (program is null)
        {
            return Result<TrainingProgramDto>.Failure($"Training program with id '{id}' was not found.");
        }

        var dto = _mapper.Map<TrainingProgramDto>(program);
        return Result<TrainingProgramDto>.Success(dto);
    }

    public async Task<PagedResult<TrainingProgramDto>> SearchAsync(
        string? searchTerm,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var result = await _programRepository.SearchAsync(searchTerm, pageNumber, pageSize, cancellationToken);
        var mapped = result.Items
            .Select(program => _mapper.Map<TrainingProgramDto>(program))
            .ToArray();

        return new PagedResult<TrainingProgramDto>(mapped, result.TotalCount, result.PageNumber, result.PageSize);
    }

    public async Task<Result<TrainingProgramDto>> UpdateAsync(
        UpdateTrainingProgramRequest request,
        CancellationToken cancellationToken = default)
    {
        var program = await _programRepository.GetByIdAsync(request.Id, cancellationToken);
        if (program is null)
        {
            throw new EntityNotFoundException(nameof(TrainingProgram), request.Id);
        }

        program.UpdateDetails(request.Name, request.Intensity, request.Description);
        _programRepository.Update(program);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Updated training program {ProgramId}", program.Id);

        var dto = _mapper.Map<TrainingProgramDto>(program);
        return Result<TrainingProgramDto>.Success(dto);
    }
}

