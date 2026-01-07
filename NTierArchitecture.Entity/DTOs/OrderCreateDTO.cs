namespace NTierArchitecture.Entity.DTOs;

public sealed record OrderCreateDTO(
    Guid ProductId,
    int Quantity);
