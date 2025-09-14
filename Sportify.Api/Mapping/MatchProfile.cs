using AutoMapper;
using Sportify.Api.DTOs.Match;
using Sportify.Domain.Entities;

namespace Sportify.Api.Mapping;

public sealed class MatchProfile : Profile
{
    public MatchProfile()
    {
        // Entity -> DTO
        CreateMap<Match, MatchListDto>();
        CreateMap<Match, MatchDetailDto>();

        // DTO -> Entity
        CreateMap<MatchCreateDto, Match>(MemberList.None)
            .ForMember(d => d.Id, o => o.Ignore());
        CreateMap<MatchUpdateDto, Match>(MemberList.None)
            .ForMember(d => d.Id, o => o.Ignore());
    }
}
