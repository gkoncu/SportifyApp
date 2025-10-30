using AutoMapper;
using Sportify.Api.DTOs.Document;
using Sportify.Domain.Entities;

namespace Sportify.Api.Mapping
{
    public sealed class DocumentProfile : Profile
    {
        public DocumentProfile()
        {
            // Entity -> DTO
            CreateMap<Document, DocumentListDto>(MemberList.Destination)
                .ForMember(d => d.UserId, o => o.MapFrom(s => s.StudentId))
                .ForMember(d => d.UploadDate, o => o.MapFrom(s => s.UploadDateUtc));

            CreateMap<Document, DocumentDetailDto>(MemberList.Destination)
                .ForMember(d => d.UserId, o => o.MapFrom(s => s.StudentId))
                .ForMember(d => d.UploadDate, o => o.MapFrom(s => s.UploadDateUtc));

            // DTO -> Entity (Create)
            CreateMap<DocumentCreateDto, Document>(MemberList.None)
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.Student, o => o.Ignore())
                .ForMember(d => d.StudentId, o => o.MapFrom(s => s.UserId))
                .ForMember(d => d.UploadDateUtc, o => o.MapFrom(_ => DateTime.UtcNow));

            // DTO -> Entity (Update)
            CreateMap<DocumentUpdateDto, Document>(MemberList.None)
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.Student, o => o.Ignore())
                .ForMember(d => d.StudentId, o => o.MapFrom(s => s.UserId))
                .ForMember(d => d.UploadDateUtc, o => o.Ignore());
        }
    }
}
