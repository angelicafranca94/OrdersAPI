using AutoMapper;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using OrdersAPI.DTOs;
using OrdersAPI.Mappings;
using OrdersAPI.Models;

namespace OrdersAPI.Tests.Mappings;

public class OrderMappingProfileTests
{
    private readonly IMapper _mapper;

    public OrderMappingProfileTests()
    {
        var loggerFactory = LoggerFactory.Create(builder => builder.AddConsole());

        var config = new MapperConfiguration(cfg =>
        {
            cfg.AllowNullDestinationValues = true;
            cfg.AddProfile(new OrderMappingProfile());
        }, loggerFactory);

        _mapper = config.CreateMapper();
    }

    [Fact(DisplayName = "Configuração deve ser válida")]
    public void ConfigurationShouldBeValid()
    {
        // Assert
        _mapper.ConfigurationProvider.AssertConfigurationIsValid();
    }

    [Fact(DisplayName = "Deve mapear CreateOrderDto para Order")]
    public void ShouldMapCreateOrderDtoToOrder()
    {
        // Arrange
        var dto = new CreateOrderDto
        {
            CustomerName = "Cliente Teste",
            OrderStatus = "NOVO",
            Items = new List<CreateOrderItemDto>
            {
                new() { ProductName = "Produto", Quantity = 2, Price = 50 }
            }
        };

        // Act
        var order = _mapper.Map<Order>(dto);

        // Assert
        order.CustomerName.Should().Be("Cliente Teste");
        order.Items.Should().HaveCount(1);
        order.Items.First().ProductName.Should().Be("Produto");
    }

    [Fact(DisplayName = "Deve mapear Order para OrderDto")]
    public void ShouldMapOrderToOrderDto()
    {
        // Arrange
        var order = new Order
        {
            Id = Guid.NewGuid(),
            CustomerName = "Cliente",
            OrderStatus = "NOVO",
            TotalAmount = 100,
            OrderDate = DateTime.UtcNow,
            Items = new List<OrderItem>
            {
                new() { Id = Guid.NewGuid(), ProductName = "Produto", Quantity = 2, Price = 50 }
            }
        };

        // Act
        var dto = _mapper.Map<OrderDto>(order);

        // Assert
        dto.CustomerName.Should().Be("Cliente");
        dto.Items.Should().HaveCount(1);
    }
}