using AutoMapper;
using Sportify.Api.DTOs.Payment;
using Sportify.Domain.Entities;

namespace Sportify.Api.Mapping;

public sealed class PaymentProfile : Profile
{
    public PaymentProfile()
    {
        // Entity -> DTO
        CreateMap<Payment, PaymentListDto>();
        CreateMap<Payment, PaymentDetailDto>();
        CreateMap<Payment, PaymentMonthlyListItemDto>();

        // DTO -> Entity
        CreateMap<PaymentCreateDto, Payment>(MemberList.None)
            .ForMember(d => d.Id, o => o.Ignore());

        CreateMap<PaymentUpdateDto, Payment>(MemberList.None)
            .ForMember(d => d.Id, o => o.Ignore());
    }
}
