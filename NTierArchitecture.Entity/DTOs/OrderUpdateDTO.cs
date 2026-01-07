namespace NTierArchitecture.Entity.DTOs;

public sealed record OrderUpdateDTO(
    Guid Id,
    Guid ProductId,
    int Quantity);
