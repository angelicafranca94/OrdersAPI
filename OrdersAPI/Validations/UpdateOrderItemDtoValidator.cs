using FluentValidation;
using OrdersAPI.DTOs;

namespace OrdersAPI.Validators;

public class UpdateOrderItemDtoValidator : AbstractValidator<UpdateOrderItemDto>
{
    public UpdateOrderItemDtoValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("Id do item é obrigatório");

        RuleFor(x => x.ProductName)
            .NotEmpty()
            .WithMessage("Nome do produto é obrigatório");

        RuleFor(x => x.Price)
            .GreaterThan(0)
            .WithMessage("Preço deve ser maior que zero");

        RuleFor(x => x.Quantity)
            .GreaterThan(0)
            .WithMessage("Quantidade deve ser maior que zero");
    }
}