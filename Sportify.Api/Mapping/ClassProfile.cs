using AutoMapper;
using Sportify.Api.DTOs.Class;
using Sportify.Domain.Entities;
using static System.Runtime.InteropServices.JavaScript.JSType;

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
        CreateMap<ClassCreateDto, ClassEntity>();
        CreateMap<ClassUpdateDto, ClassEntity>();
    }
}
