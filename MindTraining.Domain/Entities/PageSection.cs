namespace MindTraining.Domain.Entities;

public class PageSection : BaseEntity
{
    private PageSection()
    {
        // EF Core
    }

    public PageSection(
        string pageKey,
        string sectionKey,
        string slug)
    {
        PageKey = pageKey;
        SectionKey = sectionKey;
        Slug = slug;
    }

    public string PageKey { get; set; } = string.Empty;

    public string SectionKey { get; set; } = string.Empty;

    public string? TitleHe { get; set; }

    public string? SubtitleHe { get; set; }

    public string? BodyHe { get; set; }

    public string? MediaUrl { get; set; }

    public string? VideoUrl { get; set; }

    public string? ButtonTextHe { get; set; }

    public string? ButtonLink { get; set; }

    public string? JsonPayload { get; set; }

    public void UpdateContent(
        string? titleHe,
        string? subtitleHe,
        string? bodyHe,
        string? mediaUrl,
        string? videoUrl,
        string? buttonTextHe,
        string? buttonLink,
        string? jsonPayload)
    {
        TitleHe = titleHe;
        SubtitleHe = subtitleHe;
        BodyHe = bodyHe;
        MediaUrl = mediaUrl;
        VideoUrl = videoUrl;
        ButtonTextHe = buttonTextHe;
        ButtonLink = buttonLink;
        JsonPayload = jsonPayload;
        MarkUpdated();
    }
}

