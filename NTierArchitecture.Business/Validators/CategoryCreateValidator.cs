using FluentValidation;
using NTierArchitecture.Entity.DTOs;

namespace NTierArchitecture.Business.Validators;

public sealed class CategoryCreateValidator : AbstractValidator<CategoryCreateDTO>
{
    public CategoryCreateValidator()
    {
        RuleFor(c => c.Name).NotEmpty().WithMessage("Kategori adı boş olamaz");
    }
}