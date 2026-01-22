using FluentValidation.TestHelper;
using Moq;
using OrdersAPI.DTOs;
using OrdersAPI.Repositories;
using OrdersAPI.Validators;

namespace OrdersAPI.Tests.Validators;

public class UpdateOrderDtoValidatorTests
{
    private readonly UpdateOrderDtoValidator _validator;
    private readonly Mock<IOrderRepository> _mockRepository;

    public UpdateOrderDtoValidatorTests()
    {
        _mockRepository = new Mock<IOrderRepository>();
        _validator = new UpdateOrderDtoValidator(_mockRepository.Object);
    }

    [Fact(DisplayName = "Deve haver erro quando Id está vazio")]
    public void ShouldHaveErrorWhenIdIsEmpty()
    {
        // Arrange
        var dto = new UpdateOrderDto
        {
            Id = Guid.Empty,
            CustomerName = "Cliente Teste",
            OrderStatus = "NOVO",
            Items = new List<UpdateOrderItemDto>
            {
                new() { Id = Guid.NewGuid(), ProductName = "Produto", Quantity = 1, Price = 10 }
            }
        };

        // Act
        var result = _validator.TestValidate(dto);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Id)
            .WithErrorMessage("Id do pedido é obrigatório");
    }

    [Fact(DisplayName = "Deve haver erro quando NomeCliente está vazio")]
    public void ShouldHaveErrorWhenCustomerNameIsEmpty()
    {
        // Arrange
        var dto = new UpdateOrderDto
        {
            Id = Guid.NewGuid(),
            CustomerName = "",
            OrderStatus = "NOVO",
            Items = new List<UpdateOrderItemDto>
            {
                new() { Id = Guid.NewGuid(), ProductName = "Produto", Quantity = 1, Price = 10 }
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
        var dto = new UpdateOrderDto
        {
            Id = Guid.NewGuid(),
            CustomerName = "Cliente Teste",
            OrderStatus = "NOVO",
            Items = new List<UpdateOrderItemDto>()
        };

        // Act
        var result = _validator.TestValidate(dto);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Items)
            .WithErrorMessage("Pedido deve conter pelo menos um item");
    }

    [Fact(DisplayName = "Deve haver erro quando Items é null")]
    public void ShouldHaveErrorWhenItemsIsNull()
    {
        // Arrange
        var dto = new UpdateOrderDto
        {
            Id = Guid.NewGuid(),
            CustomerName = "Cliente Teste",
            OrderStatus = "NOVO",
            Items = null!
        };

        // Act
        var result = _validator.TestValidate(dto);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Items);
    }

    [Fact(DisplayName = "Não deve haver erro quando input é válido")]
    public void ShouldNotHaveErrorWhenValid()
    {
        // Arrange
        var dto = new UpdateOrderDto
        {
            Id = Guid.NewGuid(),
            CustomerName = "Cliente Teste",
            OrderStatus = "NOVO",
            Items = new List<UpdateOrderItemDto>
            {
                new() { Id = Guid.NewGuid(), ProductName = "Produto 1", Quantity = 2, Price = 50.00m }
            }
        };

        // Act
        var result = _validator.TestValidate(dto);

        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact(DisplayName = "Deve validar itens com erro quando item é inválido")]
    public void ShouldValidateItemsWithErrorWhenItemIsInvalid()
    {
        // Arrange
        var dto = new UpdateOrderDto
        {
            Id = Guid.NewGuid(),
            CustomerName = "Cliente Teste",
            OrderStatus = "NOVO",
            Items = new List<UpdateOrderItemDto>
            {
                new() { Id = Guid.NewGuid(), ProductName = "", Quantity = 0, Price = 0 }
            }
        };

        // Act
        var result = _validator.TestValidate(dto);

        // Assert
        result.ShouldHaveValidationErrorFor("Items[0].ProductName");
        result.ShouldHaveValidationErrorFor("Items[0].Quantity");
        result.ShouldHaveValidationErrorFor("Items[0].Price");
    }
}