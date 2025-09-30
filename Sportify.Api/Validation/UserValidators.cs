using FluentValidation;
using Sportify.Api.DTOs.User;

namespace Sportify.Api.Validation;

public sealed class UserCreateDtoValidator : AbstractValidator<UserCreateDto>
{
    public UserCreateDtoValidator()
    {
        RuleFor(x => x.Username).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(200);
        RuleFor(x => x.Password).NotEmpty().MinimumLength(6).MaximumLength(100);
        RuleFor(x => x.Role).NotEmpty().MaximumLength(50);
    }
}

public sealed class UserUpdateDtoValidator : AbstractValidator<UserUpdateDto>
{
    public UserUpdateDtoValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
        RuleFor(x => x.Username).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(200);
        RuleFor(x => x.Role).NotEmpty().MaximumLength(50);
    }
}

public sealed class CreateStudentRequestValidator : AbstractValidator<CreateStudentRequest>
{
    public CreateStudentRequestValidator()
    {
        RuleFor(x => x.FirstName)
            .NotEmpty().WithMessage("Ad zorunludur.")
            .MaximumLength(100);

        RuleFor(x => x.LastName)
            .NotEmpty().WithMessage("Soyad zorunludur.")
            .MaximumLength(100);

        RuleFor(x => x.StudentAge)
            .GreaterThanOrEqualTo(3).WithMessage("Öğrenci yaşı en az 3 olmalıdır.")
            .LessThanOrEqualTo(100);

        RuleFor(x => x.Team).MaximumLength(100).When(x => x.Team != null);
        RuleFor(x => x.Address).MaximumLength(256).When(x => x.Address != null);

        RuleFor(x => x.Email).EmailAddress().When(x => !string.IsNullOrWhiteSpace(x.Email));
        RuleFor(x => x.Phone).MinimumLength(7).MaximumLength(32).When(x => !string.IsNullOrWhiteSpace(x.Phone));

        RuleFor(x => x.FatherEmail).EmailAddress().When(x => !string.IsNullOrWhiteSpace(x.FatherEmail));
        RuleFor(x => x.MotherEmail).EmailAddress().When(x => !string.IsNullOrWhiteSpace(x.MotherEmail));
    }
}
