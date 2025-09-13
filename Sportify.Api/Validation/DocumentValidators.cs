using FluentValidation;
using Sportify.Api.DTOs.Document;

namespace Sportify.Api.Validation;

public sealed class DocumentCreateDtoValidator : AbstractValidator<DocumentCreateDto>
{
    public DocumentCreateDtoValidator()
    {
        RuleFor(x => x.FileName).NotEmpty().MaximumLength(260);
        RuleFor(x => x.ContentType).NotEmpty().MaximumLength(120);
        RuleFor(x => x.Size).GreaterThan(0);
        RuleFor(x => x.UserId).GreaterThan(0).When(x => x.UserId.HasValue);
        RuleFor(x => x.ClassId).GreaterThan(0).When(x => x.ClassId.HasValue);
        RuleFor(x => x.Note).MaximumLength(1000).When(x => x.Note != null);
    }
}

public sealed class DocumentUpdateDtoValidator : AbstractValidator<DocumentUpdateDto>
{
    public DocumentUpdateDtoValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
        RuleFor(x => x.FileName).NotEmpty().MaximumLength(260);
        RuleFor(x => x.ContentType).NotEmpty().MaximumLength(120);
        RuleFor(x => x.Size).GreaterThan(0);
        RuleFor(x => x.UserId).GreaterThan(0).When(x => x.UserId.HasValue);
        RuleFor(x => x.ClassId).GreaterThan(0).When(x => x.ClassId.HasValue);
        RuleFor(x => x.Note).MaximumLength(1000).When(x => x.Note != null);
    }
}
