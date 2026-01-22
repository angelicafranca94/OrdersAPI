using FluentValidation.TestHelper;
using OrdersAPI.DTOs;
using OrdersAPI.Validators;

namespace OrdersAPI.Tests.Validators;

public class CreateOrderItemDtoValidatorTests
{
    private readonly CreateOrderItemDtoValidator _validator;

    public CreateOrderItemDtoValidatorTests()
    {
        _validator = new CreateOrderItemDtoValidator();
    }

    [Fact(DisplayName = "Deve haver erro quando quantidade é 0")]
    public void ShouldHaveErrorWhenQuantityIsZero()
    {
        // Arrange
        var dto = new CreateOrderItemDto
        {
            ProductName = "Produto",
            Quantity = 0,
            Price = 10
        };

        // Act
        var result = _validator.TestValidate(dto);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Quantity)
            .WithErrorMessage("Quantidade deve ser maior que zero");
    }

    [Fact(DisplayName = "Deve haver erro quando Price é 0")]
    public void ShouldHaveErrorWhenPriceIsZero()
    {
        // Arrange
        var dto = new CreateOrderItemDto
        {
            ProductName = "Produto",
            Quantity = 1,
            Price = 0
        };

        // Act
        var result = _validator.TestValidate(dto);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Price)
            .WithErrorMessage("Preço deve ser maior que zero");
    }

    [Theory(DisplayName = "Deve haver erro quando Price é negativo")]
    [InlineData(-1)]
    [InlineData(-10)]
    public void ShouldHaveErrorWhenQuantityIsNegative(int quantity)
    {
        // Arrange
        var dto = new CreateOrderItemDto
        {
            ProductName = "Produto",
            Quantity = quantity,
            Price = 10
        };

        // Act
        var result = _validator.TestValidate(dto);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Quantity);
    }
}