using AutoMapper;
using Sportify.Api.DTOs.Document;
using Sportify.Domain.Entities;

namespace Sportify.Api.Profiles
{
    public sealed class DocumentProfile : Profile
    {
        public DocumentProfile()
        {
            CreateMap<Document, DocumentListDto>();
            CreateMap<Document, DocumentDetailDto>();

            CreateMap<DocumentCreateDto, Document>(MemberList.None)
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.Student, o => o.Ignore())
                .ForMember(d => d.UploadDateUtc, o => o.MapFrom(_ => DateTime.UtcNow));

            CreateMap<DocumentUpdateDto, Document>(MemberList.None)
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.Student, o => o.Ignore())
                .ForMember(d => d.UploadDateUtc, o => o.Ignore());
        }
    }
}
