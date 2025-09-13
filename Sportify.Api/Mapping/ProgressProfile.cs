using AutoMapper;
using Sportify.Api.DTOs.Progress;
using Sportify.Domain.Entities;

namespace Sportify.Api.Mapping;

public sealed class ProgressProfile : Profile
{
    public ProgressProfile()
    {
        // Entity -> DTO
        CreateMap<Progress, ProgressListDto>();
        CreateMap<Progress, ProgressDetailDto>();

        // DTO -> Entity
        CreateMap<ProgressCreateDto, Progress>(MemberList.None)
            .ForMember(d => d.Id, o => o.Ignore());
        CreateMap<ProgressUpdateDto, Progress>(MemberList.None)
            .ForMember(d => d.Id, o => o.Ignore());
    }
}
