namespace OrdersAPI.DTOs;

public class UpdateOrderDto
{
    public Guid Id { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string OrderStatus { get; set; } = string.Empty;
    public List<UpdateOrderItemDto> Items { get; set; } = new();
}