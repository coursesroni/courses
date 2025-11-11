using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MindTraining.Application.Interfaces;
using MindTraining.Domain.Common;
using MindTraining.Domain.DTOs;
using MindTraining.Domain.DTOs.Requests;

namespace MindTraining.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TrainingProgramsController : ControllerBase
{
    private readonly ITrainingProgramService _trainingProgramService;

    public TrainingProgramsController(ITrainingProgramService trainingProgramService)
    {
        _trainingProgramService = trainingProgramService;
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await _trainingProgramService.GetByIdAsync(id, cancellationToken);

        return result.Succeeded
            ? Ok(result.Value)
            : NotFound(new { message = result.Error });
    }

    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResult<TrainingProgramDto>>> Search(
        [FromQuery] string? searchTerm,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        var result = await _trainingProgramService.SearchAsync(searchTerm, page, pageSize, cancellationToken);
        return Ok(result);
    }

    [Authorize]
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create(
        [FromBody] CreateTrainingProgramRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _trainingProgramService.CreateAsync(request, cancellationToken);

        if (!result.Succeeded || result.Value is null)
        {
            return BadRequest(new { message = result.Error });
        }

        return CreatedAtAction(nameof(GetById), new { id = result.Value.Id }, result.Value);
    }

    [Authorize]
    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(
        Guid id,
        [FromBody] UpdateTrainingProgramRequest request,
        CancellationToken cancellationToken)
    {
        if (id != request.Id)
        {
            return BadRequest(new { message = "Route id must match payload id." });
        }

        var result = await _trainingProgramService.UpdateAsync(request, cancellationToken);

        return result.Succeeded
            ? NoContent()
            : NotFound(new { message = result.Error });
    }

    [Authorize]
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var result = await _trainingProgramService.DeleteAsync(id, cancellationToken);

        return result.Succeeded
            ? NoContent()
            : NotFound(new { message = result.Error });
    }
}

