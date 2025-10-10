using AutoMapper;
using Sportify.Api.DTOs.Attendance;
using Sportify.Api.DTOs.Event;
using Sportify.Domain.Entities;

namespace Sportify.Api.Mapping;

public sealed class EventProfile : Profile
{
    public EventProfile()
    {
        // Entity -> DTO
        CreateMap<Event, EventListDto>()
            .ForMember(d => d.StartTime, opt => opt.MapFrom(s => s.StartAt))
            .ForMember(d => d.EndTime, opt => opt.MapFrom(s => s.EndAt))
            .ForMember(d => d.ClassName, opt => opt.MapFrom(s => s.Class != null ? s.Class.Name : null));

        CreateMap<Event, EventDetailDto>()
            .ForMember(d => d.StartTime, opt => opt.MapFrom(s => s.StartAt))
            .ForMember(d => d.EndTime, opt => opt.MapFrom(s => s.EndAt))
            .ForMember(d => d.MatchDetail, opt => opt.MapFrom(s => s.MatchDetail))
            .ForMember(d => d.ClassName, opt => opt.MapFrom(s => s.Class != null ? s.Class.Name : null));

        CreateMap<EventMatchDetail, MatchDetailDto>().ReverseMap();

        // DTO -> Entity
        CreateMap<EventCreateDto, Event>()
            .ForMember(d => d.Id, opt => opt.Ignore())
            .ForMember(d => d.CreatedAt, opt => opt.Ignore())
            .ForMember(d => d.CreatedBy, opt => opt.Ignore())
            .ForMember(d => d.StartAt, opt => opt.MapFrom(s => s.StartTime))
            .ForMember(d => d.EndAt, opt => opt.MapFrom(s => s.EndTime));

        CreateMap<EventUpdateDto, Event>()
            .ForMember(d => d.StartAt, opt => opt.MapFrom(s => s.StartTime))
            .ForMember(d => d.EndAt, opt => opt.MapFrom(s => s.EndTime));
    }
}
