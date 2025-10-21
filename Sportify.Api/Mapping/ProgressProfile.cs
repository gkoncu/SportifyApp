using AutoMapper;
using Sportify.Api.DTOs.Progress;
using Sportify.Domain.Entities;

public sealed class ProgressProfile : Profile
{
    public ProgressProfile()
    {
        CreateMap<Progress, ProgressListDto>();
        CreateMap<Progress, ProgressDetailDto>();

        CreateMap<ProgressCreateDto, Progress>()
            .ForMember(d => d.Id, o => o.Ignore());

        CreateMap<ProgressUpdateDto, Progress>()
            .ForMember(d => d.Id, o => o.Ignore());
    }
}
