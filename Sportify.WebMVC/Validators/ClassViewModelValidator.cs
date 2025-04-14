using FluentValidation;
using Sportify.WebMVC.Models;

namespace Sportify.WebMVC.Validators
{
    public class ClassViewModelValidator : AbstractValidator<ClassViewModel>
    {
        public ClassViewModelValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Sınıf adı boş olamaz.")
                .MaximumLength(50).WithMessage("Sınıf adı en fazla 50 karakter olabilir.");
        }
    }
    
    
}
