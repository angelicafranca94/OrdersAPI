using AutoMapper;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using OrdersAPI.DTOs;
using OrdersAPI.Mappings;
using OrdersAPI.Models;
using OrdersAPI.Repositories;
using OrdersAPI.Services;

namespace OrdersAPI.Tests.Services;

public class OrderServiceTests
{
    private readonly Mock<IOrderRepository> _mockRepository;
    private readonly IMapper _mapper;
    private readonly OrderService _service;

    public OrderServiceTests()
    {
        _mockRepository = new Mock<IOrderRepository>();

        var loggerFactory = LoggerFactory.Create(builder => builder.AddConsole());

        var config = new MapperConfiguration(cfg =>
        {
            cfg.AllowNullDestinationValues = true;
            cfg.AddProfile(new OrderMappingProfile());
        }, loggerFactory);

        _mapper = config.CreateMapper();

        _service = new OrderService(_mockRepository.Object, _mapper);
    }

    [Fact(DisplayName = "CreateAsync deve cacular valor total")]
    public async Task CreateAsyncShouldCalculateTotalAmountCorrectly()
    {
        // Arrange
        var createDto = new CreateOrderDto
        {
            CustomerName = "Cliente Teste",
            Items = new List<CreateOrderItemDto>
            {
                new() { ProductName = "Produto 1", Quantity = 2, Price = 50.00m },
                new() { ProductName = "Produto 2", Quantity = 3, Price = 30.00m }
            }
        };

        _mockRepository.Setup(x => x.CreateAsync(It.IsAny<Order>()))
            .Returns(Task.CompletedTask);

        // Act
        var result = await _service.CreateAsync(createDto);

        // Assert
        result.TotalAmount.Should().Be(190.00f); // (2*50) + (3*30) = 190
        _mockRepository.Verify(x => x.CreateAsync(It.Is<Order>(o => o.TotalAmount == 190.00f)), Times.Once);
    }

    [Fact(DisplayName = "CreateAsync deve setar data")]
    public async Task CreateAsyncShouldSetOrderDateToUtcNow()
    {
        // Arrange
        var createDto = new CreateOrderDto
        {
            CustomerName = "Cliente Teste",
            Items = new List<CreateOrderItemDto>
            {
                new() { ProductName = "Produto", Quantity = 1, Price = 10.00m }
            }
        };

        var beforeTest = DateTime.UtcNow;
        _mockRepository.Setup(x => x.CreateAsync(It.IsAny<Order>()))
            .Returns(Task.CompletedTask);

        // Act
        await _service.CreateAsync(createDto);
        var afterTest = DateTime.UtcNow;

        // Assert
        _mockRepository.Verify(x => x.CreateAsync(It.Is<Order>(o =>
            o.OrderDate >= beforeTest && o.OrderDate <= afterTest)), Times.Once);
    }

    [Fact(DisplayName = "CancelOrderAsync deve retornar erro quando pedido está pago")]
    public async Task CancelOrderAsyncShouldReturnErrorWhenOrderIsPaid()
    {
        // Arrange
        var orderId = Guid.NewGuid();
        var order = new Order
        {
            Id = orderId,
            OrderStatus = "PAGO",
            CustomerName = "Cliente",
            TotalAmount = 100
        };

        _mockRepository.Setup(x => x.GetByIdAsync(orderId))
            .ReturnsAsync(order);

        // Act
        var (success, errorMessage) = await _service.CancelOrderAsync(orderId);

        // Assert
        success.Should().BeFalse();
        errorMessage.Should().Be("Pedido pago não pode ser cancelado");
        _mockRepository.Verify(x => x.UpdateAsync(It.IsAny<Order>()), Times.Never);
    }


    [Fact(DisplayName = "CancelOrderAsync deve retornar erro quando pedido não for encontrado")]
    public async Task CancelOrderAsyncShouldReturnErrorWhenOrderNotFound()
    {
        // Arrange
        var orderId = Guid.NewGuid();
        _mockRepository.Setup(x => x.GetByIdAsync(orderId))
            .ReturnsAsync((Order?)null);

        // Act
        var (success, errorMessage) = await _service.CancelOrderAsync(orderId);

        // Assert
        success.Should().BeFalse();
        errorMessage.Should().Be("Pedido não encontrado");
    }

    [Theory(DisplayName = "UpdateAsync deve recalcular valor total")]
    [InlineData(1, 10, 10)]
    [InlineData(5, 20, 100)]
    [InlineData(3, 33.33, 99.99)]
    public async Task UpdateAsyncShouldRecalculateTotalAmount(int quantity, decimal price, float expectedTotal)
    {
        // Arrange
        var updateDto = new UpdateOrderDto
        {
            Id = Guid.NewGuid(),
            CustomerName = "Cliente",
            OrderStatus = "NOVO",
            Items = new List<UpdateOrderItemDto>
            {
                new() { Id = Guid.NewGuid(), ProductName = "Produto", Quantity = quantity, Price = price }
            }
        };

        _mockRepository.Setup(x => x.UpdateAsync(It.IsAny<Order>()))
            .Returns(Task.CompletedTask);

        // Act
        var result = await _service.UpdateAsync(updateDto);

        // Assert
        result.TotalAmount.Should().BeApproximately(expectedTotal, 0.01f);
    }
}