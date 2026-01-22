namespace OrdersAPI.DTOs;

public class OrderDto
{
    public Guid Id { get; set; }
    public DateTime OrderDate { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string OrderStatus { get; set; } = string.Empty;
    public float TotalAmount { get; set; }
    public List<OrderItemDto> Items { get; set; } = new();
}
