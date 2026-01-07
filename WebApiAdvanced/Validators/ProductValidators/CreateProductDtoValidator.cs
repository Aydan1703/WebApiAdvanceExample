using FluentValidation;
using WebApiAdvanced.Entities.DTOs.ProductDTOs;

namespace WebApiAdvanced.Validators.ProductValidators
{
    public class CreateProductDtoValidator : AbstractValidator<CreatedCategoryDto>
    {
        public CreateProductDtoValidator()
        {
            RuleFor(p => p.Name).NotEmpty().NotNull().MinimumLength(3).MaximumLength(100);
            RuleFor(p => p.Description).MaximumLength(100);
            RuleFor(p => p.Price).NotEmpty().NotNull().GreaterThan(0);
        }
    }
}
