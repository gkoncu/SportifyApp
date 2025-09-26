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
        CreateMap<Event, EventListDto>();
        CreateMap<Event, EventDetailDto>();

        // DTO -> Entity
        CreateMap<EventCreateDto, Event>(MemberList.None)
            .ForMember(d => d.Id, o => o.Ignore());
        CreateMap<EventUpdateDto, Event>(MemberList.None)
            .ForMember(d => d.Id, o => o.Ignore());

        CreateMap<Event, EventListItemDto>();
        CreateMap<Event, EventDetailDto>()
            .ForMember(d => d.MatchDetail, opt =>
                opt.MapFrom(s => s.MatchDetail));

        CreateMap<EventMatchDetail, MatchDetailDto>().ReverseMap();

        CreateMap<CreateEventRequest, Event>()
            .ForMember(d => d.Id, opt => opt.Ignore())
            .ForMember(d => d.CreatedAt, opt => opt.Ignore())
            .ForMember(d => d.CreatedBy, opt => opt.Ignore());

        CreateMap<UpdateEventRequest, Event>()
            .ForAllMembers(opt => opt.Condition((src, _, value) => value != null && !(value is string s && s == null)));

        CreateMap<EventAttendance, EventAttendanceItemDto>()
            .ForMember(d => d.StudentName, opt => opt.Ignore());

    }
}
