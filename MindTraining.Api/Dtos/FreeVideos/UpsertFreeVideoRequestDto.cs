using System.ComponentModel.DataAnnotations;

namespace MindTraining.Api.Dtos.FreeVideos;

public class UpsertFreeVideoRequestDto
{
    [Required]
    [StringLength(200)]
    public string TitleHe { get; set; } = string.Empty;

    [Required]
    [StringLength(200)]
    public string Slug { get; set; } = string.Empty;

    public string? BodyHe { get; set; }

    [Required]
    [StringLength(200)]
    public string YoutubeId { get; set; } = string.Empty;

    [Range(0, int.MaxValue)]
    public int? EpisodeNumber { get; set; }

    [Range(0, int.MaxValue)]
    public int? OrderIndex { get; set; }

    public bool? IsEnabled { get; set; }
}
