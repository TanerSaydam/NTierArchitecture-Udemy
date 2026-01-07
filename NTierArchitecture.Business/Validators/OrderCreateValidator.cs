using FluentValidation;
using NTierArchitecture.Entity.DTOs;

namespace NTierArchitecture.Business.Validators;

public sealed class OrderCreateValidator : AbstractValidator<OrderCreateDTO>
{
    public OrderCreateValidator()
    {
        RuleFor(c => c.Quantity).GreaterThan(0).WithMessage("Sipariş adedi 0 dan büyük olmalıdır");
    }
}
