using FluentValidation;
using OrdersAPI.DTOs;

namespace OrdersAPI.Validators;

public class CreateOrderDtoValidator : AbstractValidator<CreateOrderDto>
{
    public CreateOrderDtoValidator()
    {
        RuleFor(x => x.CustomerName)
            .NotEmpty()
            .WithMessage("Nome do cliente é obrigatório");

        RuleFor(x => x.Items)
            .NotEmpty()
            .WithMessage("Pedido deve conter pelo menos um item")
            .Must(items => items != null && items.Count > 0)
            .WithMessage("Pedido deve conter pelo menos um item");

        RuleForEach(x => x.Items)
            .SetValidator(new CreateOrderItemDtoValidator());
    }
}