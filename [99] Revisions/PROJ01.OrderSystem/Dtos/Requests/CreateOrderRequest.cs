namespace PROJ01.OrderSystem.Dtos.Requests;

public sealed class CreateOrderRequest
{
    public string CustomerName { get; set; } = string.Empty;
    public List<CreateOrderItemRequest> Items { get; set; } = new();
}

