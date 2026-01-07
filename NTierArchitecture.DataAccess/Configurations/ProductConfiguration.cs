using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NTierArchitecture.Entity.Models;

namespace NTierArchitecture.DataAccess.Configurations;

internal sealed class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.HasIndex(i => i.Name).IsUnique();
        builder.Property(p => p.UnitPrice).HasColumnType("money");
        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}
