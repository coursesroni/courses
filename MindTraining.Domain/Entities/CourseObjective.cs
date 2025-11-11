namespace MindTraining.Domain.Entities;

public class CourseObjective : BaseEntity
{
    private CourseObjective()
    {
        // EF Core
    }

    public CourseObjective(string textHe, int orderIndex, Guid courseId)
    {
        TextHe = textHe;
        OrderIndex = orderIndex;
        CourseId = courseId;
    }

    public string TextHe { get; set; } = string.Empty;

    public Guid CourseId { get; set; }

    public Course Course { get; set; } = null!;
}

