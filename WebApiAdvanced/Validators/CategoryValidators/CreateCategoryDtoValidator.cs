using FluentValidation;
using WebApiAdvanced.Entities.DTOs.CategoryDTOs;

namespace WebApiAdvanced.Validators.CategoryValidators
{
    public class CreateCategoryDtoValidator:AbstractValidator<UpdatedCategoryDto>
    {
        public CreateCategoryDtoValidator()
        {
            RuleFor(c=>c.Name).NotEmpty().NotNull().MinimumLength(3).MaximumLength(100);
            RuleFor(c=>c.Description).MaximumLength(100);
        }
    }
}
