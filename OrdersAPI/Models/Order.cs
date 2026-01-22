namespace OrdersAPI.Models;

public class Order
{
    public Guid Id { get; set; }
    public DateTime OrderDate { get; set; }
    public string CustomerName { get; set; }

    public string OrderStatus { get; set; }
   public float TotalAmount { get; set; }
    public IEnumerable<OrderItem>? Items { get; set; }
}
