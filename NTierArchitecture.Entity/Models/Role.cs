using NTierArchitecture.Entity.Abstractions;

namespace NTierArchitecture.Entity.Models;

public sealed class Role : AbstractEntity
{
    public string Name { get; set; } = default!;
}