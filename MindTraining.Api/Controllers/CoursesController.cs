using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MindTraining.Api.Dtos.Courses;
using MindTraining.Domain.Entities;
using MindTraining.Infrastructure.Persistence;

namespace MindTraining.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CoursesController : ControllerBase
{
    private readonly AppDbContext _context;

    public CoursesController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetCourses(
        [FromQuery] bool includeDisabled = false,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var query = _context.Courses
                .AsNoTracking();

            if (!includeDisabled)
            {
                query = query.Where(course => course.IsEnabled);
            }

            var courses = await query
                .OrderBy(course => course.OrderIndex)
                .Select(course => new CourseSummaryDto(
                    course.Id,
                    course.Slug,
                    course.TitleHe,
                    course.ShortHe ?? course.BodyHe,
                    course.ShortHe,
                    course.BodyHe,
                    course.DurationHours,
                    course.IsCEU,
                    course.CEUHours,
                    course.Price,
                    course.ThumbnailUrl,
                    course.ThumbnailAltHe,
                    course.VideoTrailerUrl,
                    course.OrderIndex,
                    course.LearningObjectives
                        .OrderBy(objective => objective.OrderIndex)
                        .Select(objective => new CourseObjectiveDto(objective.TextHe, objective.OrderIndex))
                        .ToArray()
                ))
                .ToListAsync(cancellationToken);

            return Ok(new
            {
                totalCount = courses.Count,
                items = courses
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new
            {
                error = "Failed to retrieve courses.",
                details = ex.Message
            });
        }
    }

    [HttpGet("slug/{slug}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetCourseBySlug(string slug, CancellationToken cancellationToken)
    {
        var course = await _context.Courses
            .AsNoTracking()
            .Where(course => course.Slug == slug && course.IsEnabled)
            .Select(course => new CourseDetailDto(
                course.Id,
                course.Slug,
                course.TitleHe,
                course.ShortHe,
                course.BodyHe,
                course.DurationHours,
                course.IsCEU,
                course.CEUHours,
                course.Price,
                course.ThumbnailUrl,
                course.ThumbnailAltHe,
                course.VideoTrailerUrl,
                course.OrderIndex,
                course.LearningObjectives
                    .OrderBy(objective => objective.OrderIndex)
                    .Select(objective => new CourseObjectiveDto(objective.TextHe, objective.OrderIndex))
                    .ToArray(),
                _context.Testimonials
                    .AsNoTracking()
                    .Where(testimonial => testimonial.CourseId == course.Id)
                    .OrderBy(testimonial => testimonial.OrderIndex)
                    .Select(testimonial => new TestimonialDto(
                        testimonial.Id,
                        testimonial.FullName,
                        testimonial.RoleHe,
                        testimonial.QuoteHe))
                    .ToArray()
            ))
            .FirstOrDefaultAsync(cancellationToken);

        if (course is null)
        {
            return NotFound();
        }

        return Ok(course);
    }

    [HttpGet("{id:guid}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetCourseById(Guid id, CancellationToken cancellationToken)
    {
        var course = await _context.Courses
            .AsNoTracking()
            .Where(c => c.Id == id && c.IsEnabled)
            .Select(c => new CourseDetailDto(
                c.Id,
                c.Slug,
                c.TitleHe,
                c.ShortHe,
                c.BodyHe,
                c.DurationHours,
                c.IsCEU,
                c.CEUHours,
                c.Price,
                c.ThumbnailUrl,
                c.ThumbnailAltHe,
                c.VideoTrailerUrl,
                c.OrderIndex,
                c.LearningObjectives
                    .OrderBy(o => o.OrderIndex)
                    .Select(o => new CourseObjectiveDto(o.TextHe, o.OrderIndex))
                    .ToArray(),
                _context.Testimonials
                    .AsNoTracking()
                    .Where(testimonial => testimonial.CourseId == c.Id)
                    .OrderBy(testimonial => testimonial.OrderIndex)
                    .Select(testimonial => new TestimonialDto(
                        testimonial.Id,
                        testimonial.FullName,
                        testimonial.RoleHe,
                        testimonial.QuoteHe))
                    .ToArray()))
            .FirstOrDefaultAsync(cancellationToken);

        if (course is null)
        {
            return NotFound();
        }

        return Ok(course);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> CreateCourse([FromBody] UpsertCourseRequestDto request, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        var slugExists = await _context.Courses
            .AnyAsync(course => course.Slug == request.Slug, cancellationToken);

        if (slugExists)
        {
            ModelState.AddModelError(nameof(request.Slug), "Slug already exists.");
            return ValidationProblem(ModelState);
        }

        var course = new Course(
            request.TitleHe,
            request.Slug,
            request.ShortHe ?? string.Empty,
            request.BodyHe,
            request.DurationHours,
            request.IsCeu,
            request.CeuHours,
            request.Price,
            request.ThumbnailUrl,
            request.VideoTrailerUrl);

        course.ThumbnailAltHe = request.ThumbnailAltHe ?? string.Empty;
        course.SetOrder(request.OrderIndex);
        course.IsEnabled = request.IsEnabled;

        foreach (var objective in request.LearningObjectives.OrderBy(o => o.OrderIndex))
        {
            course.AddLearningObjective(objective.TextHe, objective.OrderIndex);
        }

        _context.Courses.Add(course);
        await _context.SaveChangesAsync(cancellationToken);

        var created = await BuildCourseDetailDto(course.Id, cancellationToken);

        return CreatedAtAction(nameof(GetCourseBySlug), new { slug = created.Slug }, created);
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> UpdateCourse(Guid id, [FromBody] UpsertCourseRequestDto request, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        var course = await _context.Courses
            .Include(c => c.LearningObjectives)
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

        if (course is null)
        {
            return NotFound();
        }

        var slugConflict = await _context.Courses
            .AnyAsync(c => c.Slug == request.Slug && c.Id != id, cancellationToken);

        if (slugConflict)
        {
            ModelState.AddModelError(nameof(request.Slug), "Slug already exists.");
            return ValidationProblem(ModelState);
        }

        course.UpdateDetails(
            request.TitleHe,
            request.ShortHe ?? string.Empty,
            request.BodyHe,
            request.DurationHours,
            request.IsCeu,
            request.CeuHours,
            request.Price,
            request.ThumbnailUrl,
            request.VideoTrailerUrl);
        course.ThumbnailAltHe = request.ThumbnailAltHe ?? string.Empty;
        course.UpdateSlug(request.Slug);
        course.SetOrder(request.OrderIndex);
        course.IsEnabled = request.IsEnabled;

        var existingObjectives = course.LearningObjectives.ToDictionary(o => o.Id);
        var incomingObjectivesById = request.LearningObjectives
            .Where(o => o.Id.HasValue)
            .ToDictionary(o => o.Id!.Value, o => o);

        foreach (var existing in existingObjectives.Values)
        {
            if (!incomingObjectivesById.TryGetValue(existing.Id, out var incoming))
            {
                _context.Remove(existing);
                continue;
            }

            existing.TextHe = incoming.TextHe;
            existing.OrderIndex = incoming.OrderIndex;
            existing.MarkUpdated();
        }

        foreach (var newObjective in request.LearningObjectives.Where(o => !o.Id.HasValue))
        {
            course.AddLearningObjective(newObjective.TextHe, newObjective.OrderIndex);
        }

        await _context.SaveChangesAsync(cancellationToken);

        var updated = await BuildCourseDetailDto(course.Id, cancellationToken);

        return Ok(updated);
    }

    [HttpPut("slug/{slug}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> UpdateCourseBySlug(string slug, [FromBody] UpsertCourseRequestDto request, CancellationToken cancellationToken)
    {
        var course = await _context.Courses
            .Where(c => c.Slug == slug)
            .Select(c => c.Id)
            .FirstOrDefaultAsync(cancellationToken);

        if (course == Guid.Empty)
        {
            return NotFound();
        }

        return await UpdateCourse(course, request, cancellationToken);
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteCourse(Guid id, CancellationToken cancellationToken)
    {
        var course = await _context.Courses
            .Include(c => c.LearningObjectives)
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

        if (course is null)
        {
            return NotFound();
        }

        _context.RemoveRange(course.LearningObjectives);
        _context.Courses.Remove(course);
        await _context.SaveChangesAsync(cancellationToken);

        return NoContent();
    }

    private async Task<CourseDetailDto> BuildCourseDetailDto(Guid courseId, CancellationToken cancellationToken)
    {
        var course = await _context.Courses
            .AsNoTracking()
            .Where(c => c.Id == courseId)
            .Select(c => new CourseDetailDto(
                c.Id,
                c.Slug,
                c.TitleHe,
                c.ShortHe,
                c.BodyHe,
                c.DurationHours,
                c.IsCEU,
                c.CEUHours,
                c.Price,
                c.ThumbnailUrl,
                c.ThumbnailAltHe,
                c.VideoTrailerUrl,
                c.OrderIndex,
                c.LearningObjectives
                    .OrderBy(o => o.OrderIndex)
                    .Select(o => new CourseObjectiveDto(o.TextHe, o.OrderIndex))
                    .ToArray(),
                _context.Testimonials
                    .AsNoTracking()
                    .Where(testimonial => testimonial.CourseId == c.Id)
                    .OrderBy(testimonial => testimonial.OrderIndex)
                    .Select(testimonial => new TestimonialDto(
                        testimonial.Id,
                        testimonial.FullName,
                        testimonial.RoleHe,
                        testimonial.QuoteHe))
                    .ToArray()))
            .FirstAsync(cancellationToken);

        return course;
    }
}

