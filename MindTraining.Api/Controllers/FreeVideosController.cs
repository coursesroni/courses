using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MindTraining.Api.Dtos.FreeVideos;
using MindTraining.Domain.Entities;
using MindTraining.Infrastructure.Persistence;

namespace MindTraining.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class FreeVideosController : ControllerBase
{
    private readonly AppDbContext _context;

    public FreeVideosController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetFreeVideos(
        [FromQuery] bool includeDisabled = false,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var query = _context.FreeVideos.AsNoTracking();

            if (!includeDisabled)
            {
                query = query.Where(video => video.IsEnabled);
            }

            var videos = await query
                .OrderBy(video => video.OrderIndex)
                .ThenBy(video => video.EpisodeNumber)
                .Select(video => new FreeVideoDto(
                    video.Id,
                    video.Slug,
                    video.TitleHe,
                    video.BodyHe,
                    video.YoutubeId,
                    video.EpisodeNumber,
                    video.OrderIndex,
                    video.IsEnabled))
                .ToListAsync(cancellationToken);

            return Ok(new
            {
                totalCount = videos.Count,
                items = videos,
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new
            {
                error = "Failed to retrieve free videos.",
                details = ex.Message,
            });
        }
    }

    [HttpGet("{id:guid}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetFreeVideo(Guid id, CancellationToken cancellationToken)
    {
        var video = await BuildFreeVideoDtoAsync(id, cancellationToken);
        if (video is null)
        {
            return NotFound();
        }

        return Ok(video);
    }

    [HttpGet("slug/{slug}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetFreeVideoBySlug(string slug, CancellationToken cancellationToken)
    {
        var video = await _context.FreeVideos
            .AsNoTracking()
            .Where(v => v.Slug == slug)
            .Select(v => new FreeVideoDto(
                v.Id,
                v.Slug,
                v.TitleHe,
                v.BodyHe,
                v.YoutubeId,
                v.EpisodeNumber,
                v.OrderIndex,
                v.IsEnabled))
            .FirstOrDefaultAsync(cancellationToken);

        if (video is null)
        {
            return NotFound();
        }

        return Ok(video);
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Editor")]
    public async Task<IActionResult> CreateFreeVideo([FromBody] UpsertFreeVideoRequestDto request, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        var slugExists = await _context.FreeVideos
            .AnyAsync(video => video.Slug == request.Slug, cancellationToken);

        if (slugExists)
        {
            ModelState.AddModelError(nameof(request.Slug), "Slug already exists.");
            return ValidationProblem(ModelState);
        }

        var video = new FreeVideo(
            request.TitleHe,
            request.Slug,
            request.BodyHe ?? string.Empty,
            request.YoutubeId,
            request.EpisodeNumber ?? 0)
        {
            OrderIndex = request.OrderIndex ?? 0,
            IsEnabled = request.IsEnabled ?? true,
        };

        _context.FreeVideos.Add(video);
        await _context.SaveChangesAsync(cancellationToken);

        var created = await BuildFreeVideoDtoAsync(video.Id, cancellationToken);
        if (created is null)
        {
            return CreatedAtAction(nameof(GetFreeVideoBySlug), new { slug = video.Slug }, new FreeVideoDto(
                video.Id,
                video.Slug,
                video.TitleHe,
                video.BodyHe,
                video.YoutubeId,
                video.EpisodeNumber,
                video.OrderIndex,
                video.IsEnabled));
        }

        return CreatedAtAction(nameof(GetFreeVideoBySlug), new { slug = created.Slug }, created);
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Admin,Editor")]
    public async Task<IActionResult> UpdateFreeVideo(Guid id, [FromBody] UpsertFreeVideoRequestDto request, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        var video = await _context.FreeVideos
            .FirstOrDefaultAsync(v => v.Id == id, cancellationToken);

        if (video is null)
        {
            return NotFound();
        }

        var slugConflict = await _context.FreeVideos
            .AnyAsync(v => v.Slug == request.Slug && v.Id != id, cancellationToken);

        if (slugConflict)
        {
            ModelState.AddModelError(nameof(request.Slug), "Slug already exists.");
            return ValidationProblem(ModelState);
        }

        video.UpdateDetails(
            request.TitleHe,
            request.BodyHe ?? string.Empty,
            request.YoutubeId,
            request.EpisodeNumber ?? 0);
        video.UpdateSlug(request.Slug);
        video.OrderIndex = request.OrderIndex ?? 0;
        video.IsEnabled = request.IsEnabled ?? true;

        await _context.SaveChangesAsync(cancellationToken);

        var updated = await BuildFreeVideoDtoAsync(video.Id, cancellationToken);
        return Ok(updated);
    }

    [HttpPut("slug/{slug}")]
    [Authorize(Roles = "Admin,Editor")]
    public async Task<IActionResult> UpdateFreeVideoBySlug(string slug, [FromBody] UpsertFreeVideoRequestDto request, CancellationToken cancellationToken)
    {
        var videoId = await _context.FreeVideos
            .Where(v => v.Slug == slug)
            .Select(v => v.Id)
            .FirstOrDefaultAsync(cancellationToken);

        if (videoId == Guid.Empty)
        {
            return NotFound();
        }

        return await UpdateFreeVideo(videoId, request, cancellationToken);
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteFreeVideo(Guid id, CancellationToken cancellationToken)
    {
        var video = await _context.FreeVideos
            .FirstOrDefaultAsync(v => v.Id == id, cancellationToken);

        if (video is null)
        {
            return NotFound();
        }

        _context.FreeVideos.Remove(video);
        await _context.SaveChangesAsync(cancellationToken);

        return NoContent();
    }

    [HttpDelete("slug/{slug}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteFreeVideoBySlug(string slug, CancellationToken cancellationToken)
    {
        var video = await _context.FreeVideos
            .FirstOrDefaultAsync(v => v.Slug == slug, cancellationToken);

        if (video is null)
        {
            return NotFound();
        }

        _context.FreeVideos.Remove(video);
        await _context.SaveChangesAsync(cancellationToken);

        return NoContent();
    }

    private async Task<FreeVideoDto?> BuildFreeVideoDtoAsync(Guid id, CancellationToken cancellationToken)
    {
        return await _context.FreeVideos
            .AsNoTracking()
            .Where(v => v.Id == id)
            .Select(v => new FreeVideoDto(
                v.Id,
                v.Slug,
                v.TitleHe,
                v.BodyHe,
                v.YoutubeId,
                v.EpisodeNumber,
                v.OrderIndex,
                v.IsEnabled))
            .FirstOrDefaultAsync(cancellationToken);
    }
}
