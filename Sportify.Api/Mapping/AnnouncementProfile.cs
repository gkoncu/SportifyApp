using AutoMapper;
using Sportify.Api.DTOs.Announcement;
using Sportify.Domain.Entities;

namespace Sportify.Api.Mapping;

public sealed class AnnouncementProfile : Profile
{
    public AnnouncementProfile()
    {
        // Entity -> DTO (Read)
        CreateMap<Announcement, AnnouncementListDto>()
            .ForMember(d => d.CreatedAt, o => o.MapFrom(s => s.Date))
            .ForMember(d => d.ClassName, o => o.MapFrom(s => s.Class != null ? s.Class.Name : null));

        CreateMap<Announcement, AnnouncementDetailDto>()
            .ForMember(d => d.CreatedAt, o => o.MapFrom(s => s.Date));

        // DTO -> Entity (Write)
        CreateMap<AnnouncementCreateDto, Announcement>(MemberList.None)
            .ForMember(d => d.Id, o => o.Ignore())
            .ForMember(d => d.Date, o => o.MapFrom(_ => DateTime.UtcNow));

        CreateMap<AnnouncementUpdateDto, Announcement>(MemberList.None)
            .ForMember(d => d.Id, o => o.Ignore())
            .ForMember(d => d.Date, o => o.Ignore());
    }
}