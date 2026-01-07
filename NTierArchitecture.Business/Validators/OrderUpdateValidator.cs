using FluentValidation;
using NTierArchitecture.Entity.DTOs;

namespace NTierArchitecture.Business.Validators;

public sealed class OrderUpdateValidator : AbstractValidator<OrderUpdateDTO>
{
    public OrderUpdateValidator()
    {
        RuleFor(c => c.Quantity).GreaterThan(0).WithMessage("Sipariş adedi 0 dan büyük olmalıdır");
    }
}