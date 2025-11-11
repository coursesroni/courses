using System.ComponentModel.DataAnnotations;

namespace MindTraining.Api.Dtos.Courses;

public record CourseObjectiveRequestDto(
    Guid? Id,
    [Required] string TextHe,
    [Range(0, int.MaxValue)] int OrderIndex);


