using FluentValidation;
using OrdersAPI.DTOs;
using OrdersAPI.Repositories;

namespace OrdersAPI.Validators;

public class UpdateOrderDtoValidator : AbstractValidator<UpdateOrderDto>
{
    public UpdateOrderDtoValidator(IOrderRepository orderRepository)
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("Id do pedido é obrigatório");

        RuleFor(x => x.CustomerName)
            .NotEmpty()
            .WithMessage("Nome do cliente é obrigatório");

        RuleFor(x => x.Items)
            .NotEmpty()
            .WithMessage("Pedido deve conter pelo menos um item")
            .Must(items => items != null && items.Count > 0)
            .WithMessage("Pedido deve conter pelo menos um item");

        RuleForEach(x => x.Items)
            .SetValidator(new UpdateOrderItemDtoValidator());
    }
}