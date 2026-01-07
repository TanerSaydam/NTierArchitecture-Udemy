namespace NTierArchitecture.Entity.DTOs;

public sealed class OrderDto : AbstractEntityDto
{
    public DateTimeOffset OrderDate { get; set; }
    public Guid ProductId { get; set; }
    public string ProductName { get; set; } = default!;
    public int Quantity { get; set; }
}