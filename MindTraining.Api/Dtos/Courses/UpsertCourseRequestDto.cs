using System.ComponentModel.DataAnnotations;

namespace MindTraining.Api.Dtos.Courses;

public class UpsertCourseRequestDto
{
    [Required]
    public string TitleHe { get; set; } = string.Empty;

    [Required]
    public string Slug { get; set; } = string.Empty;

    public string? ShortHe { get; set; }

    [Required]
    public string BodyHe { get; set; } = string.Empty;

    [Range(0, int.MaxValue)]
    public int DurationHours { get; set; }

    public bool IsCeu { get; set; }

    [Range(0, int.MaxValue)]
    public int? CeuHours { get; set; }

    [Range(0, double.MaxValue)]
    public decimal? Price { get; set; }

    [Url]
    public string? ThumbnailUrl { get; set; }

    public string? ThumbnailAltHe { get; set; }

    [Url]
    public string? VideoTrailerUrl { get; set; }

    [Range(0, int.MaxValue)]
    public int OrderIndex { get; set; }

    public bool IsEnabled { get; set; } = true;

    public IList<CourseObjectiveRequestDto> LearningObjectives { get; set; } = new List<CourseObjectiveRequestDto>();
}


