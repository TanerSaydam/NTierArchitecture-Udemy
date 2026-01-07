namespace NTierArchitecture.Entity.DTOs;

public sealed record UserCreateDTO(
    string FirstName,
    string LastName,
    string UserName,
    string Email,
    string Password);