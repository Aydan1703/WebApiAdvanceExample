using FluentValidation;
using System.Data;
using WebApiAdvanced.Entities.DTOs;
using WebApiAdvanced.Entities.DTOs.CategoryDTOs;


namespace WebApiAdvanced.Validators.CategoryValidators
{
    public class UpdateCategoryDtoValidator : AbstractValidator<UpdatedCategoryDto>
    {
        public UpdateCategoryDtoValidator()
        {
            RuleFor(c => c.Name).NotEmpty().NotNull().MinimumLength(3).MaximumLength(100);
            RuleFor(c => c.Description).MaximumLength(100);
        }
    }
}
