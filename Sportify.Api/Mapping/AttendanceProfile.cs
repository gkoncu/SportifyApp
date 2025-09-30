using AutoMapper;
using Sportify.Api.DTOs.Attendance;
using Sportify.Domain.Entities;

namespace Sportify.Api.Mapping;

public class AttendanceProfile : Profile
{
    public AttendanceProfile()
    {
        // Attendance -> StudentAttendanceHistoryItem
        CreateMap<Attendance, StudentAttendanceHistoryItem>()
            .ForMember(d => d.AttendanceId, m => m.MapFrom(s => s.Id))
            .ForMember(d => d.EventId, m => m.MapFrom(s => s.EventId))
            .ForMember(d => d.EventDateUtc, m => m.MapFrom(s => s.EventDateUtcSnapshot ?? (DateTime?)s.Event!.StartAt))
            .ForMember(d => d.ClassId, m => m.MapFrom(s => s.ClassIdSnapshot ?? s.Event!.ClassId))
            .ForMember(d => d.Type, m => m.MapFrom(s => s.Event != null ? (int?)s.Event.Type : null))
            .ForMember(d => d.Title, m => m.MapFrom(s => s.Event != null ? s.Event.Title : null))
            .ForMember(d => d.Status, m => m.MapFrom(s => s.Status))
            .ForMember(d => d.Note, m => m.MapFrom(s => s.Note));
    }
}
