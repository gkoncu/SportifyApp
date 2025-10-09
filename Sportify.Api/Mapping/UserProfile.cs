using AutoMapper;
using Sportify.Api.DTOs.Account;
using Sportify.Api.DTOs.User;
using Sportify.Domain.Entities;

namespace Sportify.Api.Mapping
{
    public sealed class UserProfile : Profile
    {
        public UserProfile()
        {
            CreateMap<CreateStudentRequest, User>()
                .ForMember(d => d.Username, opt => opt.Ignore())
                .ForMember(d => d.Role, opt => opt.Ignore())
                .ForMember(d => d.IsActive, opt => opt.Ignore())
                .ForMember(d => d.RegistrationDate, opt => opt.Ignore())
                .ForMember(d => d.LastPaymentDate, opt => opt.Ignore())
                .ForMember(d => d.PaymentCompleted, opt => opt.Ignore())
                .ForMember(d => d.ClassId, opt => opt.Ignore())
                .ForMember(d => d.PasswordHash, opt => opt.Ignore())
                .ForAllMembers(opt => opt.Condition((src, dest, srcMember) => srcMember != null));

            CreateMap<UpdateStudentRequest, User>()
                .ForMember(d => d.Username, opt => opt.Ignore())
                .ForMember(d => d.Role, opt => opt.Ignore())
                .ForMember(d => d.IsActive, opt => opt.Ignore())
                .ForMember(d => d.RegistrationDate, opt => opt.Ignore())
                .ForMember(d => d.LastPaymentDate, opt => opt.Ignore())
                .ForMember(d => d.PaymentCompleted, opt => opt.Ignore())
                .ForMember(d => d.ClassId, opt => opt.Ignore())
                .ForMember(d => d.PasswordHash, opt => opt.Ignore())
                .ForAllMembers(opt => opt.Condition((src, dest, srcMember) => srcMember != null));
        }
    }
}
