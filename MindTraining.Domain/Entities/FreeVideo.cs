namespace MindTraining.Domain.Entities;

public class FreeVideo : BaseEntity
{
    private FreeVideo()
    {
        // EF Core
    }

    public FreeVideo(
        string titleHe,
        string slug,
        string bodyHe,
        string youtubeId,
        int episodeNumber)
    {
        TitleHe = titleHe;
        Slug = slug;
        BodyHe = bodyHe;
        YoutubeId = youtubeId;
        EpisodeNumber = episodeNumber;
    }

    public string TitleHe { get; set; } = string.Empty;

    public string BodyHe { get; set; } = string.Empty;

    public string YoutubeId { get; set; } = string.Empty;

    public int EpisodeNumber { get; set; }

    public void UpdateDetails(
        string titleHe,
        string bodyHe,
        string youtubeId,
        int episodeNumber)
    {
        TitleHe = titleHe;
        BodyHe = bodyHe;
        YoutubeId = youtubeId;
        EpisodeNumber = episodeNumber;
        MarkUpdated();
    }

    public void UpdateSlug(string slug)
    {
        Slug = slug;
        MarkUpdated();
    }
}

