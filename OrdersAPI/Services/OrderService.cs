using AutoMapper;
using OrdersAPI.DTOs;
using OrdersAPI.Models;
using OrdersAPI.Repositories;

namespace OrdersAPI.Services;

public class OrderService : IOrderService
{
    private readonly IOrderRepository _orderRepository;
    private readonly IMapper _mapper;
    public OrderService(IOrderRepository orderRepository, IMapper mapper)
    {
        _orderRepository = orderRepository;
        _mapper = mapper;
    }

    public async Task<OrderDto> CreateAsync(CreateOrderDto createOrderDto)
    {
        createOrderDto.OrderStatus = "NOVO";

        var order = _mapper.Map<Order>(createOrderDto);

        order.TotalAmount = CalculateTotalAmount(order.Items);
        order.OrderDate = DateTime.UtcNow;

        await _orderRepository.CreateAsync(order);

        return _mapper.Map<OrderDto>(order);
    }

    public async Task<IEnumerable<OrderDto>> GetAllOrdersAsync()
    {
        var orders = await _orderRepository.GetAllAsync();
        return _mapper.Map<IEnumerable<OrderDto>>(orders);
    }

    public async Task<OrderDto> GetOrderById(Guid id)
    {
        var order = await _orderRepository.GetByIdAsync(id);
        
        return _mapper.Map<OrderDto>(order);
    }

    public async Task<IEnumerable<OrderDto>> GetOrdersByStatusAsync(string status)
    {
        var orders = await _orderRepository.GetAllAsync();
        var filteredOrders = orders.Where(o => o.OrderStatus.Equals(status, StringComparison.OrdinalIgnoreCase));
        return _mapper.Map<IEnumerable<OrderDto>>(filteredOrders);
    }

    public async Task<OrderDto> UpdateAsync(UpdateOrderDto updateOrderDto)
    {
        var order = _mapper.Map<Order>(updateOrderDto);

        order.TotalAmount = CalculateTotalAmount(order.Items);

        await _orderRepository.UpdateAsync(order);
        return _mapper.Map<OrderDto>(order);
    }

    public async Task<(bool Success, string? ErrorMessage)> CancelOrderAsync(Guid orderId)
    {
        var order = await _orderRepository.GetByIdAsync(orderId);

        if (order == null)
            return (false, "Pedido não encontrado");

        if (order.OrderStatus.ToUpper() == "PAGO")
            return (false, "Pedido pago não pode ser cancelado");

        if (order.OrderStatus.ToUpper() == "CANCELADO")
            return (false, "Pedido já está cancelado");

        order.OrderStatus = "CANCELADO";
        await _orderRepository.UpdateAsync(order);

        return (true, null);
    }

    public async Task DeleteAsync(Guid orderId)
    {
        var order = await _orderRepository.GetByIdAsync(orderId);

        if (order == null)
            throw new KeyNotFoundException($"Pedido {orderId} não encontrado.");

        await _orderRepository.DeleteAsync(order);
    }

    private static float CalculateTotalAmount(IEnumerable<OrderItem>? items)
    {
        if (items == null || !items.Any())
            return 0;

        return (float)items.Sum(i => i.Quantity * i.Price);
    }
}