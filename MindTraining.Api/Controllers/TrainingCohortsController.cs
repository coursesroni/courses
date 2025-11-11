using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MindTraining.Api.Dtos.TrainingCohorts;
using MindTraining.Infrastructure.Persistence;

namespace MindTraining.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TrainingCohortsController : ControllerBase
{
    private readonly AppDbContext _context;

    public TrainingCohortsController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetCohorts(
        [FromQuery] bool upcomingOnly = false,
        CancellationToken cancellationToken = default)
    {
        var query = _context.TrainingCohorts
            .AsNoTracking()
            .Where(cohort => cohort.IsEnabled);

        if (upcomingOnly)
        {
            query = query.Where(cohort => cohort.StartDate >= DateOnly.FromDateTime(DateTime.UtcNow.Date));
        }

        var cohorts = await query
            .OrderBy(cohort => cohort.OrderIndex)
            .ThenBy(cohort => cohort.StartDate)
            .Select(cohort => new TrainingCohortDto(
                cohort.Id,
                cohort.Slug,
                cohort.TitleHe,
                cohort.DescriptionHe,
                cohort.StartDate,
                cohort.EndDate,
                cohort.MeetingDayOfWeek,
                cohort.MeetingStartTimeUtc,
                cohort.MeetingEndTimeUtc,
                cohort.PriceTierFull,
                cohort.PriceTierHalf,
                cohort.PriceTierRecordings,
                cohort.SignupFormUrl,
                cohort.DiscordInviteUrl,
                cohort.BonusPdfUrl,
                cohort.OrderIndex,
                cohort.IsEnabled))
            .ToListAsync(cancellationToken);

        return Ok(new
        {
            totalCount = cohorts.Count,
            items = cohorts
        });
    }
}

