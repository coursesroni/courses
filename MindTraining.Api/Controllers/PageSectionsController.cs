using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MindTraining.Api.Dtos.PageSections;
using MindTraining.Domain.Entities;
using MindTraining.Infrastructure.Persistence;

namespace MindTraining.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PageSectionsController : ControllerBase
{
    private readonly AppDbContext _context;

    public PageSectionsController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetPageSections(
        [FromQuery] string? pageKey,
        [FromQuery] bool includeDisabled = false,
        CancellationToken cancellationToken = default)
    {
        var query = _context.PageSections.AsNoTracking();

        if (!includeDisabled)
        {
            query = query.Where(section => section.IsEnabled);
        }

        if (!string.IsNullOrWhiteSpace(pageKey))
        {
            query = query.Where(section => section.PageKey == pageKey);
        }

        var sections = await query
            .OrderBy(section => section.OrderIndex)
            .Select(section => new PageSectionDto(
                section.Id,
                section.Slug,
                section.PageKey,
                section.SectionKey,
                section.TitleHe,
                section.SubtitleHe,
                section.BodyHe,
                section.MediaUrl,
                section.VideoUrl,
                section.ButtonTextHe,
                section.ButtonLink,
                section.JsonPayload,
                section.OrderIndex,
                section.IsEnabled))
            .ToListAsync(cancellationToken);

        return Ok(new
        {
            totalCount = sections.Count,
            items = sections
        });
    }

    [HttpGet("{id:guid}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetPageSection(Guid id, CancellationToken cancellationToken = default)
    {
        var section = await BuildPageSectionDtoAsync(id, cancellationToken);
        if (section is null)
        {
            return NotFound();
        }

        return Ok(section);
    }

    [HttpGet("slug/{slug}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetPageSectionBySlug(string slug, CancellationToken cancellationToken = default)
    {
        var section = await _context.PageSections
            .AsNoTracking()
            .Where(s => s.Slug == slug)
            .Select(s => new PageSectionDto(
                s.Id,
                s.Slug,
                s.PageKey,
                s.SectionKey,
                s.TitleHe,
                s.SubtitleHe,
                s.BodyHe,
                s.MediaUrl,
                s.VideoUrl,
                s.ButtonTextHe,
                s.ButtonLink,
                s.JsonPayload,
                s.OrderIndex,
                s.IsEnabled))
            .FirstOrDefaultAsync(cancellationToken);

        if (section is null)
        {
            return NotFound();
        }

        return Ok(section);
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Editor")]
    public async Task<IActionResult> CreatePageSection([FromBody] UpsertPageSectionRequestDto request, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        var slugExists = await _context.PageSections
            .AnyAsync(section => section.Slug == request.Slug, cancellationToken);

        if (slugExists)
        {
            ModelState.AddModelError(nameof(request.Slug), "Slug already exists.");
            return ValidationProblem(ModelState);
        }

        var section = new PageSection(
            request.PageKey,
            request.SectionKey,
            request.Slug)
        {
            TitleHe = request.TitleHe,
            SubtitleHe = request.SubtitleHe,
            BodyHe = request.BodyHe,
            MediaUrl = request.MediaUrl,
            VideoUrl = request.VideoUrl,
            ButtonTextHe = request.ButtonTextHe,
            ButtonLink = request.ButtonLink,
            JsonPayload = request.JsonPayload,
            OrderIndex = request.OrderIndex ?? 0,
            IsEnabled = request.IsEnabled ?? true,
        };

        _context.PageSections.Add(section);
        await _context.SaveChangesAsync(cancellationToken);

        var created = await BuildPageSectionDtoAsync(section.Id, cancellationToken);
        return CreatedAtAction(nameof(GetPageSectionBySlug), new { slug = created?.Slug ?? section.Slug }, created);
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Admin,Editor")]
    public async Task<IActionResult> UpdatePageSection(Guid id, [FromBody] UpsertPageSectionRequestDto request, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        var section = await _context.PageSections
            .FirstOrDefaultAsync(s => s.Id == id, cancellationToken);

        if (section is null)
        {
            return NotFound();
        }

        var slugConflict = await _context.PageSections
            .AnyAsync(s => s.Slug == request.Slug && s.Id != id, cancellationToken);

        if (slugConflict)
        {
            ModelState.AddModelError(nameof(request.Slug), "Slug already exists.");
            return ValidationProblem(ModelState);
        }

        section.PageKey = request.PageKey;
        section.SectionKey = request.SectionKey;
        section.Slug = request.Slug;
        section.UpdateContent(
            request.TitleHe,
            request.SubtitleHe,
            request.BodyHe,
            request.MediaUrl,
            request.VideoUrl,
            request.ButtonTextHe,
            request.ButtonLink,
            request.JsonPayload);
        section.OrderIndex = request.OrderIndex ?? 0;
        section.IsEnabled = request.IsEnabled ?? true;

        await _context.SaveChangesAsync(cancellationToken);

        var updated = await BuildPageSectionDtoAsync(section.Id, cancellationToken);
        return Ok(updated);
    }

    [HttpPut("slug/{slug}")]
    [Authorize(Roles = "Admin,Editor")]
    public async Task<IActionResult> UpdatePageSectionBySlug(string slug, [FromBody] UpsertPageSectionRequestDto request, CancellationToken cancellationToken)
    {
        var sectionId = await _context.PageSections
            .Where(s => s.Slug == slug)
            .Select(s => s.Id)
            .FirstOrDefaultAsync(cancellationToken);

        if (sectionId == Guid.Empty)
        {
            return NotFound();
        }

        return await UpdatePageSection(sectionId, request, cancellationToken);
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeletePageSection(Guid id, CancellationToken cancellationToken)
    {
        var section = await _context.PageSections
            .FirstOrDefaultAsync(s => s.Id == id, cancellationToken);

        if (section is null)
        {
            return NotFound();
        }

        _context.PageSections.Remove(section);
        await _context.SaveChangesAsync(cancellationToken);

        return NoContent();
    }

    [HttpDelete("slug/{slug}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeletePageSectionBySlug(string slug, CancellationToken cancellationToken)
    {
        var section = await _context.PageSections
            .FirstOrDefaultAsync(s => s.Slug == slug, cancellationToken);

        if (section is null)
        {
            return NotFound();
        }

        _context.PageSections.Remove(section);
        await _context.SaveChangesAsync(cancellationToken);

        return NoContent();
    }

    private async Task<PageSectionDto?> BuildPageSectionDtoAsync(Guid id, CancellationToken cancellationToken)
    {
        return await _context.PageSections
            .AsNoTracking()
            .Where(s => s.Id == id)
            .Select(section => new PageSectionDto(
                section.Id,
                section.Slug,
                section.PageKey,
                section.SectionKey,
                section.TitleHe,
                section.SubtitleHe,
                section.BodyHe,
                section.MediaUrl,
                section.VideoUrl,
                section.ButtonTextHe,
                section.ButtonLink,
                section.JsonPayload,
                section.OrderIndex,
                section.IsEnabled))
            .FirstOrDefaultAsync(cancellationToken);
    }
}

