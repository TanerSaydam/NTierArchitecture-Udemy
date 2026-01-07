namespace NTierArchitecture.Entity.DTOs;

public sealed record ProductUpdateDTO(
    Guid Id,
    string Name,
    decimal UnitPrice,
    Guid CategoryId);
