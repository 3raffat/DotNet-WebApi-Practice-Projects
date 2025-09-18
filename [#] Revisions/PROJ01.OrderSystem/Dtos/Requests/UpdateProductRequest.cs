namespace PROJ01.OrderSystem.Dtos.Requests;

public sealed class UpdateProductRequest
{
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
}