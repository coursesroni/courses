namespace MindTraining.Domain.Entities;

public class TrainingCohort : BaseEntity
{
    private TrainingCohort()
    {
        // EF Core
    }

    public TrainingCohort(
        string titleHe,
        string slug,
        string descriptionHe,
        DateOnly startDate,
        DateOnly endDate,
        DayOfWeek meetingDayOfWeek,
        TimeOnly meetingStartTimeUtc,
        TimeOnly meetingEndTimeUtc,
        decimal priceTierFull,
        decimal priceTierHalf,
        decimal priceTierRecordings,
        string? signupFormUrl,
        string? discordInviteUrl,
        string? bonusPdfUrl)
    {
        TitleHe = titleHe;
        DescriptionHe = descriptionHe;
        StartDate = startDate;
        EndDate = endDate;
        MeetingDayOfWeek = meetingDayOfWeek;
        MeetingStartTimeUtc = meetingStartTimeUtc;
        MeetingEndTimeUtc = meetingEndTimeUtc;
        PriceTierFull = priceTierFull;
        PriceTierHalf = priceTierHalf;
        PriceTierRecordings = priceTierRecordings;
        SignupFormUrl = signupFormUrl;
        DiscordInviteUrl = discordInviteUrl;
        BonusPdfUrl = bonusPdfUrl;
        Slug = slug;
    }

    public string TitleHe { get; set; } = string.Empty;

    public string DescriptionHe { get; set; } = string.Empty;

    public DateOnly StartDate { get; set; }

    public DateOnly EndDate { get; set; }

    public DayOfWeek MeetingDayOfWeek { get; set; }

    public TimeOnly MeetingStartTimeUtc { get; set; }

    public TimeOnly MeetingEndTimeUtc { get; set; }

    public decimal PriceTierFull { get; set; }

    public decimal PriceTierHalf { get; set; }

    public decimal PriceTierRecordings { get; set; }

    public string? SignupFormUrl { get; set; }

    public string? DiscordInviteUrl { get; set; }

    public string? BonusPdfUrl { get; set; }

    public void UpdateDetails(
        string titleHe,
        string descriptionHe,
        DateOnly startDate,
        DateOnly endDate,
        DayOfWeek meetingDayOfWeek,
        TimeOnly meetingStartTimeUtc,
        TimeOnly meetingEndTimeUtc,
        decimal priceTierFull,
        decimal priceTierHalf,
        decimal priceTierRecordings,
        string? signupFormUrl,
        string? discordInviteUrl,
        string? bonusPdfUrl)
    {
        TitleHe = titleHe;
        DescriptionHe = descriptionHe;
        StartDate = startDate;
        EndDate = endDate;
        MeetingDayOfWeek = meetingDayOfWeek;
        MeetingStartTimeUtc = meetingStartTimeUtc;
        MeetingEndTimeUtc = meetingEndTimeUtc;
        PriceTierFull = priceTierFull;
        PriceTierHalf = priceTierHalf;
        PriceTierRecordings = priceTierRecordings;
        SignupFormUrl = signupFormUrl;
        DiscordInviteUrl = discordInviteUrl;
        BonusPdfUrl = bonusPdfUrl;
        MarkUpdated();
    }

    public void UpdateSlug(string slug)
    {
        Slug = slug;
        MarkUpdated();
    }
}

