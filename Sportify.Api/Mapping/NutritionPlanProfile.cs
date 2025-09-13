using AutoMapper;
using Sportify.Api.DTOs.Nutrition;
using Sportify.Domain.Entities;

namespace Sportify.Api.Mapping;

public sealed class NutritionPlanProfile : Profile
{
    public NutritionPlanProfile()
    {
        // Entity -> DTO
        CreateMap<NutritionPlan, NutritionPlanListDto>();   // Eğer entity'de Date ise:
        // .ForMember(d => d.CreatedAt, o => o.MapFrom(s => s.Date));
        CreateMap<NutritionPlan, NutritionPlanDetailDto>();
        // .ForMember(d => d.CreatedAt, o => o.MapFrom(s => s.Date));

        // DTO -> Entity
        CreateMap<NutritionPlanCreateDto, NutritionPlan>(MemberList.None)
            .ForMember(d => d.Id, o => o.Ignore());
        // .ForMember(d => d.CreatedAt, o => o.MapFrom(_ => DateTime.UtcNow));
        CreateMap<NutritionPlanUpdateDto, NutritionPlan>(MemberList.None)
            .ForMember(d => d.Id, o => o.Ignore());
        // .ForMember(d => d.CreatedAt, o => o.Ignore());
    }
}
