using AutoMapper;
using Sportify.Api.DTOs.Class;
using Sportify.Domain.Entities;

namespace Sportify.Api.Mapping;

public sealed class ClassProfile : Profile
{
    public ClassProfile()
    {
        // Entity -> DTO (Read)
        CreateMap<ClassEntity, ClassListDto>()
            .ForMember(d => d.StudentCount, m => m.MapFrom(s => s.Students.Count));

        CreateMap<ClassEntity, ClassDetailDto>();

        // DTO -> Entity (Write)
        CreateMap<ClassCreateDto, ClassEntity>(MemberList.None)
            .ForMember(d => d.Id, o => o.Ignore());

        CreateMap<ClassUpdateDto, ClassEntity>(MemberList.None)
            .ForMember(d => d.Id, o => o.Ignore());
    }
}
