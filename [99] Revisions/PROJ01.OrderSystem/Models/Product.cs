namespace PROJ01.OrderSystem.Models;

public sealed class Product
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public ICollection<OrderItem> OrderItems { get; set; } = [];

}

