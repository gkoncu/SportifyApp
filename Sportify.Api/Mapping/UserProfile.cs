using AutoMapper;
using Sportify.Api.DTOs.User;
using Sportify.Domain.Entities;

namespace Sportify.Api.Mapping;

public sealed class UserProfile : Profile
{
    public UserProfile()
    {
        // Entity -> DTO
        CreateMap<User, UserProfileDto>();
        CreateMap<User, UserListDto>();

        // DTO -> Entity (Write)
        CreateMap<UserCreateDto, User>(MemberList.None)
            .ForMember(d => d.Id, o => o.Ignore())
            .ForMember(d => d.PasswordHash, o => o.Ignore());

        CreateMap<UserUpdateDto, User>(MemberList.None)
            .ForMember(d => d.PasswordHash, o => o.Ignore());
    }
}
