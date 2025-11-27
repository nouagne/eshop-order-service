using FluentValidation;
using OrderService.Domain.Entities;

namespace OrderService.Application.Validators;

public class OrderLineValidator : AbstractValidator<OrderLine>
{
    public OrderLineValidator()
    {
        RuleFor(x => x.ProductId).NotEmpty();
    }
}