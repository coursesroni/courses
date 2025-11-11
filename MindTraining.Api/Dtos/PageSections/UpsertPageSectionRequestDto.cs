using System.ComponentModel.DataAnnotations;

namespace MindTraining.Api.Dtos.PageSections;

public class UpsertPageSectionRequestDto
{
    [Required]
    [StringLength(100)]
    public string PageKey { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string SectionKey { get; set; } = string.Empty;

    [Required]
    [StringLength(150)]
    public string Slug { get; set; } = string.Empty;

    [StringLength(200)]
    public string? TitleHe { get; set; }

    [StringLength(200)]
    public string? SubtitleHe { get; set; }

    public string? BodyHe { get; set; }

    [Url]
    public string? MediaUrl { get; set; }

    [Url]
    public string? VideoUrl { get; set; }

    [StringLength(120)]
    public string? ButtonTextHe { get; set; }

    [Url]
    public string? ButtonLink { get; set; }

    public string? JsonPayload { get; set; }

    [Range(0, int.MaxValue)]
    public int? OrderIndex { get; set; }

    public bool? IsEnabled { get; set; }
}
