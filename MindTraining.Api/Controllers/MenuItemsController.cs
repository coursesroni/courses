using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MindTraining.Api.Dtos.MenuItems;
using MindTraining.Domain.Entities;
using MindTraining.Infrastructure.Persistence;

namespace MindTraining.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MenuItemsController : ControllerBase
{
    private readonly AppDbContext _context;

    public MenuItemsController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetMenuItems(
        [FromQuery] string? location,
        [FromQuery] bool includeDisabled = false,
        CancellationToken cancellationToken = default)
    {
        var query = _context.MenuItems.AsNoTracking();

        if (!includeDisabled)
        {
            query = query.Where(item => item.IsEnabled);
        }

        if (!string.IsNullOrWhiteSpace(location))
        {
            var normalisedLocation = NormaliseLocation(location);
            if (normalisedLocation is null)
            {
                return BadRequest(new { message = "Invalid location filter supplied." });
            }

            query = query.Where(item => item.Location == normalisedLocation);
        }

        var items = await query
            .OrderBy(item => item.Location)
            .ThenBy(item => item.OrderIndex)
            .Select(item => new MenuItemDto(
                item.Id,
                item.Slug,
                item.TitleHe,
                item.Href,
                item.Location,
                item.IsExternal,
                item.OrderIndex,
                item.IsEnabled))
            .ToListAsync(cancellationToken);

        return Ok(new
        {
            totalCount = items.Count,
            items
        });
    }

    [HttpGet("{id:guid}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetMenuItem(Guid id, CancellationToken cancellationToken = default)
    {
        var menuItem = await BuildMenuItemDtoAsync(id, cancellationToken);
        if (menuItem is null)
        {
            return NotFound();
        }

        return Ok(menuItem);
    }

    [HttpGet("slug/{slug}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetMenuItemBySlug(string slug, CancellationToken cancellationToken = default)
    {
        var menuItem = await _context.MenuItems
            .AsNoTracking()
            .Where(item => item.Slug == slug)
            .Select(item => new MenuItemDto(
                item.Id,
                item.Slug,
                item.TitleHe,
                item.Href,
                item.Location,
                item.IsExternal,
                item.OrderIndex,
                item.IsEnabled))
            .FirstOrDefaultAsync(cancellationToken);

        if (menuItem is null)
        {
            return NotFound();
        }

        return Ok(menuItem);
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Editor")]
    public async Task<IActionResult> CreateMenuItem(
        [FromBody] UpsertMenuItemRequestDto request,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        var location = NormaliseLocation(request.Location);
        if (location is null)
        {
            ModelState.AddModelError(nameof(request.Location), "Location must be either 'header' or 'footer'.");
            return ValidationProblem(ModelState);
        }

        var slugExists = await _context.MenuItems
            .AnyAsync(item => item.Slug == request.Slug, cancellationToken);

        if (slugExists)
        {
            ModelState.AddModelError(nameof(request.Slug), "Slug already exists.");
            return ValidationProblem(ModelState);
        }

        var orderIndex = await ResolveOrderIndexAsync(location, request.OrderIndex, cancellationToken);

        var menuItem = new MenuItem(
            request.TitleHe,
            request.Href,
            location,
            request.IsExternal ?? false,
            request.Slug,
            orderIndex)
        {
            IsEnabled = request.IsEnabled ?? true,
        };

        _context.MenuItems.Add(menuItem);
        await _context.SaveChangesAsync(cancellationToken);

        var created = await BuildMenuItemDtoAsync(menuItem.Id, cancellationToken);

        return CreatedAtAction(nameof(GetMenuItemBySlug), new { slug = created?.Slug ?? menuItem.Slug }, created);
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Admin,Editor")]
    public async Task<IActionResult> UpdateMenuItem(
        Guid id,
        [FromBody] UpsertMenuItemRequestDto request,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        var menuItem = await _context.MenuItems.FirstOrDefaultAsync(item => item.Id == id, cancellationToken);

        if (menuItem is null)
        {
            return NotFound();
        }

        var location = NormaliseLocation(request.Location);
        if (location is null)
        {
            ModelState.AddModelError(nameof(request.Location), "Location must be either 'header' or 'footer'.");
            return ValidationProblem(ModelState);
        }

        var slugConflict = await _context.MenuItems
            .AnyAsync(item => item.Slug == request.Slug && item.Id != id, cancellationToken);

        if (slugConflict)
        {
            ModelState.AddModelError(nameof(request.Slug), "Slug already exists.");
            return ValidationProblem(ModelState);
        }

        menuItem.TitleHe = request.TitleHe;
        menuItem.Href = request.Href;
        menuItem.Location = location;
        menuItem.IsExternal = request.IsExternal ?? false;
        menuItem.Slug = request.Slug;
        menuItem.OrderIndex = request.OrderIndex ?? menuItem.OrderIndex;
        menuItem.IsEnabled = request.IsEnabled ?? true;

        await _context.SaveChangesAsync(cancellationToken);

        var updated = await BuildMenuItemDtoAsync(menuItem.Id, cancellationToken);

        return Ok(updated);
    }

    [HttpPut("slug/{slug}")]
    [Authorize(Roles = "Admin,Editor")]
    public async Task<IActionResult> UpdateMenuItemBySlug(
        string slug,
        [FromBody] UpsertMenuItemRequestDto request,
        CancellationToken cancellationToken)
    {
        var menuItemId = await _context.MenuItems
            .Where(item => item.Slug == slug)
            .Select(item => item.Id)
            .FirstOrDefaultAsync(cancellationToken);

        if (menuItemId == Guid.Empty)
        {
            return NotFound();
        }

        return await UpdateMenuItem(menuItemId, request, cancellationToken);
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteMenuItem(Guid id, CancellationToken cancellationToken)
    {
        var menuItem = await _context.MenuItems.FirstOrDefaultAsync(item => item.Id == id, cancellationToken);

        if (menuItem is null)
        {
            return NotFound();
        }

        _context.MenuItems.Remove(menuItem);
        await _context.SaveChangesAsync(cancellationToken);

        return NoContent();
    }

    [HttpDelete("slug/{slug}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteMenuItemBySlug(string slug, CancellationToken cancellationToken)
    {
        var menuItem = await _context.MenuItems.FirstOrDefaultAsync(item => item.Slug == slug, cancellationToken);

        if (menuItem is null)
        {
            return NotFound();
        }

        _context.MenuItems.Remove(menuItem);
        await _context.SaveChangesAsync(cancellationToken);

        return NoContent();
    }

    private static string? NormaliseLocation(string? location)
    {
        if (string.IsNullOrWhiteSpace(location))
        {
            return null;
        }

        var candidate = location.Trim().ToLowerInvariant();
        return candidate switch
        {
            "header" => "header",
            "footer" => "footer",
            _ => null,
        };
    }

    private async Task<int> ResolveOrderIndexAsync(string location, int? requestedIndex, CancellationToken cancellationToken)
    {
        if (requestedIndex.HasValue && requestedIndex.Value >= 0)
        {
            return requestedIndex.Value;
        }

        var maxOrder = await _context.MenuItems
            .Where(item => item.Location == location)
            .Select(item => (int?)item.OrderIndex)
            .DefaultIfEmpty(-1)
            .MaxAsync(cancellationToken);

        return (maxOrder ?? -1) + 1;
    }

    private async Task<MenuItemDto?> BuildMenuItemDtoAsync(Guid id, CancellationToken cancellationToken)
    {
        return await _context.MenuItems
            .AsNoTracking()
            .Where(item => item.Id == id)
            .Select(item => new MenuItemDto(
                item.Id,
                item.Slug,
                item.TitleHe,
                item.Href,
                item.Location,
                item.IsExternal,
                item.OrderIndex,
                item.IsEnabled))
            .FirstOrDefaultAsync(cancellationToken);
    }
}


