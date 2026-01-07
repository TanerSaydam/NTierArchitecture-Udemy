namespace NTierArchitecture.Entity.DTOs;

public sealed record ProductCreateDTO(
    string Name,
    decimal UnitPrice,
    Guid CategoryId);
