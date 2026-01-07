using FluentValidation;
using Microsoft.AspNetCore.Mvc.ApiExplorer;
using WebApiAdvanced.Entities.DTOs.OrderItemDTOs;
using WebApiAdvanced.Entities.DTOs.ProductDTOs;

namespace WebApiAdvanced.Validators.OrderItemValidators
{
    public class CreateOrderItemValidator: AbstractValidator<CreatedOrderItemDto>
    {
            public CreateOrderItemValidator()
            {
                RuleFor(oi => oi.Name).NotEmpty().NotNull().MinimumLength(3).MaximumLength(100);
                RuleFor(oi => oi.Description).MaximumLength(100);
                RuleFor(oi => oi.Price).NotEmpty().NotNull().GreaterThan(0);
            }
    }
    
}

