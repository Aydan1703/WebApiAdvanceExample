using FluentValidation;
using WebApiAdvanced.Entities.DTOs.OrderDTOs;

namespace WebApiAdvanced.Validators.OrderValidators
{
    public class UpdateOrderValidator : AbstractValidator<UpdatedOrderDto>
    {
        public UpdateOrderValidator()
        {
            RuleFor(o => o.Name).NotEmpty().NotNull().MinimumLength(3).MaximumLength(100);
            RuleFor(o => o.Description).MaximumLength(100);

        }
    }
}
