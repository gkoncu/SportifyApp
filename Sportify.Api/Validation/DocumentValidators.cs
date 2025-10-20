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

public sealed class DocumentUploadDtoValidator : AbstractValidator<DocumentUploadDto>
{
    private static readonly HashSet<string> AllowedContentTypes = new(StringComparer.OrdinalIgnoreCase)
        {
            "application/pdf",
            "image/jpeg",
            "image/png",
            "application/msword",
            "application/vnd.openxmlformats-officedocument.wordprocessingml.document"
        };

    private const long MaxSizeBytes = 10 * 1024 * 1024; // 10 MB

    public DocumentUploadDtoValidator()
    {
        RuleFor(x => x.UserId)
            .GreaterThan(0);

        RuleFor(x => x.File)
            .NotNull().WithMessage("Dosya zorunludur.")
            .Must(f => f is not null && f.Length > 0).WithMessage("Dosya boş olamaz.")
            .Must(f => f is not null && f.Length <= MaxSizeBytes)
                .WithMessage($"Dosya boyutu {(MaxSizeBytes / (1024 * 1024))}MB'ı geçemez.");

        When(x => x.File is not null, () =>
        {
            RuleFor(x => x.File!.ContentType)
                .NotEmpty().WithMessage("İçerik türü belirtilmeli.")
                .Must(ct => ct is not null && AllowedContentTypes.Contains(ct!))
                .WithMessage("Desteklenmeyen içerik türü.");
        });
    }
}