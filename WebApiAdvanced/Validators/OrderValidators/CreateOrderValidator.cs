using FluentValidation;
using System.Xml.Linq;
using WebApiAdvanced.Entities.DTOs.CategoryDTOs;
using WebApiAdvanced.Entities.DTOs.OrderDTOs;

namespace WebApiAdvanced.Validators.OrderValidators
{
    public class CreateOrderValidator : AbstractValidator<CreatedOrderDto>
    {
        public CreateOrderValidator()
        {
                RuleFor(o => o.Name).NotEmpty().NotNull().MinimumLength(3).MaximumLength(100);
                RuleFor(o => o.Description).MaximumLength(100);
            
        }
    }
}
