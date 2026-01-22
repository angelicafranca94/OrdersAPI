using System.Text.Json.Serialization;

namespace OrdersAPI.DTOs;

public class CreateOrderDto
{
    public string CustomerName { get; set; } = string.Empty;

    [JsonIgnore]
    public string OrderStatus { get; set; } = string.Empty;
    public List<CreateOrderItemDto> Items { get; set; } = new();
}