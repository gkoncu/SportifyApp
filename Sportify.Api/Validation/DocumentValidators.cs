using FluentValidation;
using Sportify.Api.DTOs.Document;

namespace Sportify.Api.Validation;

public sealed class DocumentCreateDtoValidator : AbstractValidator<DocumentCreateDto>
{
    public DocumentCreateDtoValidator()
    {
        RuleFor(x => x.UserId).GreaterThan(0);
        RuleFor(x => x.FileName).NotEmpty();
        RuleFor(x => x.FilePath).NotEmpty();
        RuleFor(x => x.FileType).NotEmpty().MaximumLength(50);
    }
}

public sealed class DocumentUpdateDtoValidator : AbstractValidator<DocumentUpdateDto>
{
    public DocumentUpdateDtoValidator()
    {
        RuleFor(x => x.UserId).GreaterThan(0);
        RuleFor(x => x.FileName).NotEmpty();
        RuleFor(x => x.FilePath).NotEmpty();
        RuleFor(x => x.FileType).NotEmpty().MaximumLength(50);
    }
}
