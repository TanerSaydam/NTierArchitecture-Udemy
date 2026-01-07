namespace NTierArchitecture.Entity.DTOs;

public abstract class AbstractEntityDto
{
    public Guid Id { get; set; }
    public Guid CreatedUserId { get; set; }
    public string CreatedUserName { get; set; } = default!;
    public DateTimeOffset CreatedAt { get; set; }
    public Guid? UpdatedUserId { get; set; }
    public string? UpdatedUserName { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
    public bool IsDeleted { get; set; }
    public Guid? DeletedUserId { get; set; }
    public DateTimeOffset? DeletedAt { get; set; }
    public string? DeletedUserName { get; set; }
}
