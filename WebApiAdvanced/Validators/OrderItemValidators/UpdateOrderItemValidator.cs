using FluentValidation;
using WebApiAdvanced.Entities.DTOs.OrderItemDTOs;

namespace WebApiAdvanced.Validators.OrderItemValidators
{
    public class UpdateOrderItemValidator : AbstractValidator<UpdatedOrderItemDto>
    {
        public UpdateOrderItemValidator()
            {
                RuleFor(oi => oi.Name).NotEmpty().NotNull().MinimumLength(3).MaximumLength(100);
                RuleFor(oi => oi.Description).MaximumLength(100);
                RuleFor(oi => oi.Price).NotEmpty().NotNull().GreaterThan(0);
            }
        }
    }

