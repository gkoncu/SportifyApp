using AutoMapper;
using Sportify.Api.DTOs.Announcement;
using Sportify.Domain.Entities;

namespace Sportify.Api.Mapping;

public sealed class AnnouncementProfile : Profile
{
    public AnnouncementProfile()
    {
        // Entity -> DTO (Read)
        CreateMap<Announcement, AnnouncementListDto>();
        CreateMap<Announcement, AnnouncementDetailDto>();

        // DTO -> Entity (Write)
        CreateMap<AnnouncementCreateDto, Announcement>();
        CreateMap<AnnouncementUpdateDto, Announcement>();
    }
}
