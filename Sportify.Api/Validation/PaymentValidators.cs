using FluentValidation;
using Sportify.Api.DTOs.Payment;

namespace Sportify.Api.Validation;

// CREATE
public sealed class PaymentCreateDtoValidator : AbstractValidator<PaymentCreateDto>
{
    public PaymentCreateDtoValidator()
    {
        RuleFor(x => x.StudentId)
            .GreaterThan(0)
            .WithMessage("Öğrenci seçilmelidir.");

        RuleFor(x => x.Amount)
            .GreaterThan(0m)
            .WithMessage("Tutar 0'dan büyük olmalıdır.")
            // decimal(18,2) şemasına uygunluk:
            .PrecisionScale(18, 2, true)
            .WithMessage("Tutar en fazla 2 ondalık basamak içerebilir ve toplam basamak 18'i aşamaz.");

        RuleFor(x => x.DateUtc)
            .NotEmpty()
            .WithMessage("Ödeme tarihi zorunludur.")
            .Must(d => d.Kind == DateTimeKind.Utc || d.Kind == DateTimeKind.Unspecified)
            .WithMessage("Tarih UTC olmalıdır (veya timezone'suz gönderin).")
            .LessThanOrEqualTo(_ => DateTime.UtcNow.AddMinutes(5))
            .WithMessage("Ödeme tarihi gelecekte olamaz.");

        RuleFor(x => x.Description)
            .MaximumLength(250)
            .WithMessage("Açıklama en fazla 250 karakter olabilir.");
    }
}

// UPDATE
public sealed class PaymentUpdateDtoValidator : AbstractValidator<PaymentUpdateDto>
{
    public PaymentUpdateDtoValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0)
            .WithMessage("Geçersiz kimlik.");

        RuleFor(x => x.StudentId)
            .GreaterThan(0)
            .WithMessage("Öğrenci seçilmelidir.");

        RuleFor(x => x.Amount)
            .GreaterThan(0m)
            .WithMessage("Tutar 0'dan büyük olmalıdır.")
            .PrecisionScale(18, 2, true)
            .WithMessage("Tutar en fazla 2 ondalık basamak içerebilir ve toplam basamak 18'i aşamaz.");

        RuleFor(x => x.DateUtc)
            .NotEmpty()
            .WithMessage("Ödeme tarihi zorunludur.")
            .Must(d => d.Kind == DateTimeKind.Utc || d.Kind == DateTimeKind.Unspecified)
            .WithMessage("Tarih UTC olmalıdır (veya timezone'suz gönderin).")
            .LessThanOrEqualTo(_ => DateTime.UtcNow.AddMinutes(5))
            .WithMessage("Ödeme tarihi gelecekte olamaz.");

        RuleFor(x => x.Description)
            .MaximumLength(250)
            .WithMessage("Açıklama en fazla 250 karakter olabilir.");
    }
}
