using AutoMapper;
using Sportify.Api.DTOs.Nutrition;
using Sportify.Domain.Entities;

namespace Sportify.Api.Mapping;

public sealed class NutritionPlanProfile : Profile
{
    public NutritionPlanProfile()
    {
        // Entity -> DTO
        CreateMap<NutritionPlan, NutritionPlanListDto>();
        CreateMap<NutritionPlan, NutritionPlanDetailDto>();

        // DTO -> Entity
        CreateMap<NutritionPlanCreateDto, NutritionPlan>(MemberList.None)
            .ForMember(d => d.Id, o => o.Ignore())
            .ForMember(d => d.UploadedAt, o => o.MapFrom(_ => DateTime.UtcNow));

        CreateMap<NutritionPlanUpdateDto, NutritionPlan>(MemberList.None)
            .ForMember(d => d.Id, o => o.Ignore())
            .ForMember(d => d.UploadedAt, o => o.Ignore()); // güncellemede tarihi koru
    }
}
