using AutoMapper;
using Sportify.Api.DTOs.Attendance;
using Sportify.Domain.Entities;

namespace Sportify.Api.Mapping;

public sealed class AttendanceProfile : Profile
{
    public AttendanceProfile()
    {
        // Entity -> DTO
        CreateMap<Attendance, AttendanceListDto>();
        CreateMap<Attendance, AttendanceDetailDto>();

        // DTO -> Entity
        CreateMap<AttendanceCreateDto, Attendance>(MemberList.None)
            .ForMember(d => d.Id, o => o.Ignore());
        CreateMap<AttendanceUpdateDto, Attendance>(MemberList.None)
            .ForMember(d => d.Id, o => o.Ignore());
    }
}
