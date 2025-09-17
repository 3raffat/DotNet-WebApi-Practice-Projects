namespace PROJ01.OrderSystem.Models;

public sealed class OrderItem
{
    public Guid Id { get; set; }
    public Guid ProductId { get; set; }
    public Product Product { get; set; } = null!;
    public Guid OrderId { get; set; }
    public Order Order { get; set; } = null!;

    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}