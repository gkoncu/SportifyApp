using AutoMapper;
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
    }
}
