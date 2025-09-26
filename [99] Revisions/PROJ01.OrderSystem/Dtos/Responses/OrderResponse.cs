namespace PROJ01.OrderSystem.Dtos.Responses;

public sealed class OrderResponse
{

    public Guid Id { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public DateTime OrderDate { get; set; } = DateTime.UtcNow;
    public decimal TotalAmount { get; set; }
    public List<OrderItemResponse> Items { get; set; } = new();

}