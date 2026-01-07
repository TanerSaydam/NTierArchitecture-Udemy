namespace NTierArchitecture.Entity.DTOs;

public sealed class ProductDto : AbstractEntityDto
{
    public string Name { get; set; } = default!;
    public decimal UnitPrice { get; set; }
    public Guid CategoryId { get; set; }
    public string CategoryName { get; set; } = default!;
}
