namespace PROJ01.OrderSystem.Dtos.Requests;


public sealed class UpdateOrderRequest
{
    public string CustomerName { get; set; } = string.Empty;
    public List<UpdateOrderItemRequest> Items { get; set; } = new();
}
