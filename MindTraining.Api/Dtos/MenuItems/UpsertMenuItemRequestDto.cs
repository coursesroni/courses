using System.ComponentModel.DataAnnotations;

namespace MindTraining.Api.Dtos.MenuItems;

public class UpsertMenuItemRequestDto
{
    private const string LocationPattern = "^(header|footer)$";

    [Required]
    [StringLength(120)]
    public string TitleHe { get; set; } = string.Empty;

    [Required]
    [StringLength(300)]
    public string Href { get; set; } = string.Empty;

    [Required]
    [RegularExpression(LocationPattern, ErrorMessage = "Location must be either 'header' or 'footer'.")]
    public string Location { get; set; } = string.Empty;

    public bool? IsExternal { get; set; }

    [Required]
    [StringLength(150)]
    public string Slug { get; set; } = string.Empty;

    [Range(0, int.MaxValue)]
    public int? OrderIndex { get; set; }

    public bool? IsEnabled { get; set; }
}


