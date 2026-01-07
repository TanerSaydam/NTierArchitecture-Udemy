namespace NTierArchitecture.Entity.DTOs;

public sealed record UserRoleCreateDTO(
    Guid UserId,
    Guid RoleId);