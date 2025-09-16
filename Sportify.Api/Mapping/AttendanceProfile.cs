// Sportify.Api/Mapping/AttendanceProfile.cs
using AutoMapper;
using Sportify.Api.DTOs.Attendance;
using Sportify.Domain.Entities;

namespace Sportify.Api.Mapping;

public sealed class AttendanceProfile : Profile
{
    public AttendanceProfile()
    {
        // Entity -> DTO
        CreateMap<Attendance, AttendanceListDto>()
            .ForMember(d => d.UserId, o => o.MapFrom(s => s.StudentId))
            .ForMember(d => d.Date, o => o.MapFrom(s => s.DateUtc));

        CreateMap<Attendance, AttendanceDetailDto>()
            .ForMember(d => d.UserId, o => o.MapFrom(s => s.StudentId))
            .ForMember(d => d.Date, o => o.MapFrom(s => s.DateUtc))
            .ForMember(d => d.Note, o => o.Ignore());

        // DTO -> Entity
        CreateMap<AttendanceCreateDto, Attendance>(MemberList.None)
            .ForMember(d => d.Id, o => o.Ignore())
            .ForMember(d => d.StudentId, o => o.MapFrom(s => s.UserId))
            .ForMember(d => d.DateUtc, o => o.MapFrom(s => s.Date));

        CreateMap<AttendanceUpdateDto, Attendance>(MemberList.None)
            .ForMember(d => d.Id, o => o.Ignore())
            .ForMember(d => d.StudentId, o => o.MapFrom(s => s.UserId))
            .ForMember(d => d.DateUtc, o => o.MapFrom(s => s.Date));
    }
}
