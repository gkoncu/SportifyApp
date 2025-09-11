using FluentValidation;
using Sportify.Api.DTOs.Announcement;

namespace Sportify.Api.Validation;

public sealed class AnnouncementCreateDtoValidator : AbstractValidator<AnnouncementCreateDto>
{
    public AnnouncementCreateDtoValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(150);
        RuleFor(x => x.Content).NotEmpty().MaximumLength(4000);
        RuleFor(x => x.ClassId).GreaterThan(0).When(x => x.ClassId.HasValue);
    }
}

public sealed class AnnouncementUpdateDtoValidator : AbstractValidator<AnnouncementUpdateDto>
{
    public AnnouncementUpdateDtoValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
        RuleFor(x => x.Title).NotEmpty().MaximumLength(150);
        RuleFor(x => x.Content).NotEmpty().MaximumLength(4000);
        RuleFor(x => x.ClassId).GreaterThan(0).When(x => x.ClassId.HasValue);
    }
}
