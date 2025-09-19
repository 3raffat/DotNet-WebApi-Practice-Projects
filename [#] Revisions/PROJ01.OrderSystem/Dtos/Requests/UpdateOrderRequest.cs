namespace PROJ01.OrderSystem.Dtos.Requests;


public sealed class UpdateOrderRequest
{
    public List<UpdateOrderItemRequest> Items { get; set; } = new();
}
