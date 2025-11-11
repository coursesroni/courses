namespace MindTraining.Domain.Entities;

public class Testimonial : BaseEntity
{
    private Testimonial()
    {
        // EF Core
    }

    public Testimonial(
        string fullName,
        string roleHe,
        string quoteHe,
        string avatarUrl,
        Guid? courseId,
        Guid? cohortId)
    {
        FullName = fullName;
        RoleHe = roleHe;
        QuoteHe = quoteHe;
        AvatarUrl = avatarUrl;
        CourseId = courseId;
        CohortId = cohortId;
    }

    public string FullName { get; set; } = string.Empty;

    public string RoleHe { get; set; } = string.Empty;

    public string QuoteHe { get; set; } = string.Empty;

    public string AvatarUrl { get; set; } = string.Empty;

    public Guid? CourseId { get; set; }

    public Course? Course { get; set; }

    public Guid? CohortId { get; set; }

    public TrainingCohort? Cohort { get; set; }
}

