using FluentValidation.TestHelper;
using OrdersAPI.DTOs;
using OrdersAPI.Validators;

namespace OrdersAPI.Tests.Validators;

public class CreateOrderDtoValidatorTests
{
    private readonly CreateOrderDtoValidator _validator;

    public CreateOrderDtoValidatorTests()
    {
        _validator = new CreateOrderDtoValidator();
    }

    [Fact(DisplayName = "Deve haver erro quando NomeCliente está vazio")]
    public void ShouldHaveErrorWhenCustomerNameIsEmpty()
    {
        // Arrange
        var dto = new CreateOrderDto
        {
            CustomerName = "",
            Items = new List<CreateOrderItemDto>
            {
                new() { ProductName = "Produto", Quantity = 1, Price = 10 }
            }
        };

        // Act
        var result = _validator.TestValidate(dto);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.CustomerName)
            .WithErrorMessage("Nome do cliente é obrigatório");
    }

    [Fact(DisplayName = "Deve haver erro quando Items está vazio")]
    public void ShouldHaveErrorWhenItemsIsEmpty()
    {
        // Arrange
        var dto = new CreateOrderDto
        {
            CustomerName = "Cliente Teste",
            Items = new List<CreateOrderItemDto>()
        };

        // Act
        var result = _validator.TestValidate(dto);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Items)
            .WithErrorMessage("Pedido deve conter pelo menos um item");
    }

    [Fact(DisplayName = "Não deve haver erro quando input é válido")]
    public void ShouldNotHaveErrorWhenValid()
    {
        // Arrange
        var dto = new CreateOrderDto
        {
            CustomerName = "Cliente Teste",
            Items = new List<CreateOrderItemDto>
            {
                new() { ProductName = "Produto 1", Quantity = 2, Price = 50.00m }
            }
        };

        // Act
        var result = _validator.TestValidate(dto);

        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }
}