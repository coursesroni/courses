using System.Linq;

using AutoMapper;
using MindTraining.Domain.DTOs;
using MindTraining.Domain.DTOs.Requests;
using MindTraining.Domain.Entities;

namespace MindTraining.Application.Mappings;

public class TrainingProgramProfile : Profile
{
    public TrainingProgramProfile()
    {
        CreateMap<CreateTrainingProgramRequest, TrainingProgram>()
            .ConstructUsing(src => new TrainingProgram(src.Name, src.Intensity, src.Description))
            .AfterMap((src, dest) =>
            {
                dest.MarkUpdated();
                foreach (var session in src.Sessions.OrderBy(s => s.Order))
                {
                    var newSession = dest.AddSession(
                        session.Title,
                        session.Duration,
                        session.Order,
                        session.Description);

                    foreach (var media in session.Media)
                    {
                        newSession.AddMedia(media.Type, media.Url, media.Caption);
                    }
                }
            });

        CreateMap<TrainingProgram, TrainingProgramDto>();
        CreateMap<TrainingSession, TrainingSessionDto>();
        CreateMap<MediaResource, MediaResourceDto>();
    }
}

