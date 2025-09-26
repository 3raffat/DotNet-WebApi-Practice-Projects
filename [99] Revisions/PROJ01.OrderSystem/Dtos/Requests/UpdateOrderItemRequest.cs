namespace PROJ01.OrderSystem.Dtos.Requests;

public sealed class UpdateOrderItemRequest
{
    public Guid ProductId { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}