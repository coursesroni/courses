namespace MindTraining.Api.Dtos.FreeVideos;

public record FreeVideoDto(
    Guid Id,
    string Slug,
    string TitleHe,
    string BodyHe,
    string YoutubeId,
    int EpisodeNumber,
    int OrderIndex,
    bool IsEnabled);
