using AutoMapper;
using Sportify.Api.DTOs.Document;
using Sportify.Domain.Entities;

namespace Sportify.Api.Mapping;

public sealed class DocumentProfile : Profile
{
    public DocumentProfile()
    {
        // Entity -> DTO
        CreateMap<Document, DocumentListDto>();
        CreateMap<Document, DocumentDetailDto>();

        // DTO -> Entity
        CreateMap<DocumentCreateDto, Document>(MemberList.None)
            .ForMember(d => d.Id, o => o.Ignore())
            .ForMember(d => d.User, o => o.Ignore())   // navigation
            .ForMember(d => d.UploadDate, o => o.MapFrom(_ => DateTime.UtcNow));

        CreateMap<DocumentUpdateDto, Document>(MemberList.None)
            .ForMember(d => d.Id, o => o.Ignore())
            .ForMember(d => d.User, o => o.Ignore())
            .ForMember(d => d.UploadDate, o => o.Ignore()); // güncellemede tarihi koru
    }
}
