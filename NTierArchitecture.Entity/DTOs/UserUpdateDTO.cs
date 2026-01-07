namespace NTierArchitecture.Entity.DTOs;

public sealed record UserUpdateDTO(
    Guid Id,
    string FirstName,
    string LastName,
    string UserName,
    string Email);