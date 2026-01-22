using FluentValidation.TestHelper;
using OrdersAPI.DTOs;
using OrdersAPI.Validators;

namespace OrdersAPI.Tests.Validators;

public class UpdateOrderItemDtoValidatorTests
{
    private readonly UpdateOrderItemDtoValidator _validator;

    public UpdateOrderItemDtoValidatorTests()
    {
        _validator = new UpdateOrderItemDtoValidator();
    }

    [Fact(DisplayName = "Deve haver erro quando Id está vazio")]
    public void ShouldHaveErrorWhenIdIsEmpty()
    {
        // Arrange
        var dto = new UpdateOrderItemDto
        {
            Id = Guid.Empty,
            ProductName = "Produto",
            Quantity = 1,
            Price = 10
        };

        // Act
        var result = _validator.TestValidate(dto);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Id)
            .WithErrorMessage("Id do item é obrigatório");
    }

    [Fact(DisplayName = "Deve haver erro quando ProductName está vazio")]
    public void ShouldHaveErrorWhenProductNameIsEmpty()
    {
        // Arrange
        var dto = new UpdateOrderItemDto
        {
            Id = Guid.NewGuid(),
            ProductName = "",
            Quantity = 1,
            Price = 10
        };

        // Act
        var result = _validator.TestValidate(dto);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.ProductName)
            .WithErrorMessage("Nome do produto é obrigatório");
    }

    [Fact(DisplayName = "Deve haver erro quando quantidade é 0")]
    public void ShouldHaveErrorWhenQuantityIsZero()
    {
        // Arrange
        var dto = new UpdateOrderItemDto
        {
            Id = Guid.NewGuid(),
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
        var dto = new UpdateOrderItemDto
        {
            Id = Guid.NewGuid(),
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

    [Theory(DisplayName = "Deve haver erro quando quantidade é negativa")]
    [InlineData(-1)]
    [InlineData(-10)]
    [InlineData(-100)]
    public void ShouldHaveErrorWhenQuantityIsNegative(int quantity)
    {
        // Arrange
        var dto = new UpdateOrderItemDto
        {
            Id = Guid.NewGuid(),
            ProductName = "Produto",
            Quantity = quantity,
            Price = 10
        };

        // Act
        var result = _validator.TestValidate(dto);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Quantity);
    }

    [Theory(DisplayName = "Deve haver erro quando preço é negativo")]
    [InlineData(-1)]
    [InlineData(-10.50)]
    [InlineData(-100)]
    public void ShouldHaveErrorWhenPriceIsNegative(decimal price)
    {
        // Arrange
        var dto = new UpdateOrderItemDto
        {
            Id = Guid.NewGuid(),
            ProductName = "Produto",
            Quantity = 1,
            Price = price
        };

        // Act
        var result = _validator.TestValidate(dto);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Price);
    }

    [Fact(DisplayName = "Não deve haver erro quando input é válido")]
    public void ShouldNotHaveErrorWhenValid()
    {
        // Arrange
        var dto = new UpdateOrderItemDto
        {
            Id = Guid.NewGuid(),
            ProductName = "Produto Teste",
            Quantity = 5,
            Price = 25.50m
        };

        // Act
        var result = _validator.TestValidate(dto);

        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact(DisplayName = "Deve validar múltiplos erros simultaneamente")]
    public void ShouldValidateMultipleErrorsSimultaneously()
    {
        // Arrange
        var dto = new UpdateOrderItemDto
        {
            Id = Guid.Empty,
            ProductName = "",
            Quantity = -5,
            Price = -10
        };

        // Act
        var result = _validator.TestValidate(dto);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Id);
        result.ShouldHaveValidationErrorFor(x => x.ProductName);
        result.ShouldHaveValidationErrorFor(x => x.Quantity);
        result.ShouldHaveValidationErrorFor(x => x.Price);
    }
}