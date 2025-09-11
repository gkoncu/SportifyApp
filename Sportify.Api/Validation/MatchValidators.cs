using FluentValidation;
using Sportify.Api.DTOs.Match;

namespace Sportify.Api.Validation;

public sealed class MatchCreateDtoValidator : AbstractValidator<MatchCreateDto>
{
    public MatchCreateDtoValidator()
    {
        RuleFor(x => x.Opponent).NotEmpty().MaximumLength(150);
        RuleFor(x => x.MatchDate).NotEmpty();
        RuleFor(x => x.ClassId).GreaterThan(0).When(x => x.ClassId.HasValue);
    }
}

public sealed class MatchUpdateDtoValidator : AbstractValidator<MatchUpdateDto>
{
    public MatchUpdateDtoValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
        RuleFor(x => x.Opponent).NotEmpty().MaximumLength(150);
        RuleFor(x => x.MatchDate).NotEmpty();
        RuleFor(x => x.Result).MaximumLength(50).When(x => x.Result != null);
        RuleFor(x => x.ClassId).GreaterThan(0).When(x => x.ClassId.HasValue);
    }
}
