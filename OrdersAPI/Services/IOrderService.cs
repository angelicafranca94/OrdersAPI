using OrdersAPI.DTOs;
using OrdersAPI.Models;

namespace OrdersAPI.Services;

public interface IOrderService
{
    Task<OrderDto> CreateAsync(CreateOrderDto createOrderDto);
    Task<(bool Success, string? ErrorMessage)> CancelOrderAsync(Guid orderId);
    Task<IEnumerable<OrderDto>> GetAllOrdersAsync();
    Task<OrderDto> GetOrderById(Guid id);
    Task<IEnumerable<OrderDto>> GetOrdersByStatusAsync(string status);
    Task<OrderDto> UpdateAsync(UpdateOrderDto updateOrderDto);
    Task DeleteAsync(Guid orderId);
}