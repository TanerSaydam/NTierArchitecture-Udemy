using FluentValidation;
using NTierArchitecture.Entity.DTOs;

namespace NTierArchitecture.Business.Validators;

public sealed class ProductUpdateValidator : AbstractValidator<ProductUpdateDTO>
{
    public ProductUpdateValidator()
    {
        RuleFor(c => c.Name).NotEmpty().WithMessage("Ürün adı boş olamaz");
        RuleFor(c => c.UnitPrice).GreaterThan(0).WithMessage("Birim fiyat 0 dan büyük olmalıdır");
    }
}
