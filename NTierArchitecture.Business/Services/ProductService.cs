using Mapster;
using Microsoft.EntityFrameworkCore;
using NTierArchitecture.Business.Abstractions;
using NTierArchitecture.DataAccess.Context;
using NTierArchitecture.Entity.DTOs;
using NTierArchitecture.Entity.Models;
using NTierArchitecture.Entity.Pagination;
using TS.Result;

namespace NTierArchitecture.Business.Services;

public sealed class ProductService(ApplicationDbContext dbContext)
{
    public async Task<Result<string>> CreateAsync(ProductCreateDTO request, CancellationToken cancellationToken)
    {
        bool isNameExists = await dbContext.Products
            .AnyAsync(p => p.Name == request.Name, cancellationToken);

        if (isNameExists)
        {
            throw new ArgumentException("Bu ad daha önce kullanılmış");
        }

        Product product = request.Adapt<Product>();

        dbContext.Products.Add(product);
        await dbContext.SaveChangesAsync(cancellationToken);
        return "Ürün başarıyla kaydedildi";
    }

    public async Task<Result<ProductDto>> GetAsync(Guid id, CancellationToken cancellationToken)
    {
        ProductDto? product = await dbContext.Products
            .Where(p => p.Id == id)
            .LeftJoin(dbContext.Categories, m => m.CategoryId, m => m.Id, (product, category) => new { product, category })
            .LeftJoin(dbContext.Users, m => m.product.CreatedUserId, m => m.Id, (entity, user) => new { product = entity.product, category = entity.category, createdUser = user })
            .LeftJoin(dbContext.Users, m => m.product.UpdatedUserId, m => m.Id, (entity, user) => new { product = entity.product, category = entity.category, createdUser = entity.createdUser, updatedUser = user })
            .Select(s => new ProductDto
            {
                Id = s.product.Id,
                Name = s.product.Name,
                CategoryId = s.product.CategoryId,
                CategoryName = s.category!.Name,
                UnitPrice = s.product.UnitPrice,
                CreatedAt = s.product.CreatedAt,
                CreatedUserId = s.product.CreatedUserId,
                CreatedUserName = s.createdUser!.FullName,
                UpdatedAt = s.product.UpdatedAt,
                UpdatedUserId = s.product.UpdatedUserId,
                UpdatedUserName = s.product.UpdatedAt == null ? null : s.updatedUser!.FullName,
                IsDeleted = s.product.IsDeleted,
                DeletedAt = s.product.DeletedAt,
                DeletedUserId = s.product.DeletedUserId,
                DeletedUserName = ""
            })
            .FirstOrDefaultAsync(cancellationToken);

        ;
        if (product is null)
        {
            throw new ArgumentException("Veri bulunamadı");
        }

        return product;
    }

    public async Task<Result<PaginationResponseDto<ProductDto>>> GetAllAsync(PaginationRequestDto request, CancellationToken cancellationToken)
    {
        var res = await dbContext.Products
            .Where(p => p.Name.Contains(request.Search))
            .LeftJoin(dbContext.Categories, m => m.CategoryId, m => m.Id, (product, category) => new { product, category })
            .LeftJoin(dbContext.Users, m => m.product.CreatedUserId, m => m.Id, (entity, user) => new { product = entity.product, category = entity.category, createdUser = user })
            .LeftJoin(dbContext.Users, m => m.product.UpdatedUserId, m => m.Id, (entity, user) => new { product = entity.product, category = entity.category, createdUser = entity.createdUser, updatedUser = user })
            .Select(s => new ProductDto
            {
                Id = s.product.Id,
                Name = s.product.Name,
                CategoryId = s.product.CategoryId,
                CategoryName = s.category!.Name,
                UnitPrice = s.product.UnitPrice,
                CreatedAt = s.product.CreatedAt,
                CreatedUserId = s.product.CreatedUserId,
                CreatedUserName = s.createdUser!.FullName,
                UpdatedAt = s.product.UpdatedAt,
                UpdatedUserId = s.product.UpdatedUserId,
                UpdatedUserName = s.product.UpdatedAt == null ? null : s.updatedUser!.FullName,
                IsDeleted = s.product.IsDeleted,
                DeletedAt = s.product.DeletedAt,
                DeletedUserId = s.product.DeletedUserId,
                DeletedUserName = ""
            })
            .OrderBy(p => p.Name)
            .Pagination(request, cancellationToken);

        return res;
    }

    public async Task<Result<string>> UpdateAsync(ProductUpdateDTO request, CancellationToken cancellationToken = default)
    {
        Product? product = await dbContext.Products.FindAsync(request.Id, cancellationToken);
        if (product is null)
        {
            throw new ArgumentException("Veri bulunamadı");
        }

        if (request.Name != product.Name)
        {
            bool isNameExists = await dbContext.Products
                .AnyAsync(p => p.Name == request.Name, cancellationToken);
            if (isNameExists)
            {
                throw new ArgumentException("Ad daha önce kullanılmış");
            }
        }

        request.Adapt(product);
        dbContext.Products.Update(product);
        await dbContext.SaveChangesAsync(cancellationToken);
        return "Ürün başarıyla güncellendi";
    }

    public async Task<Result<string>> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        Product? product = await dbContext.Products.FindAsync(id, cancellationToken);
        if (product is null)
        {
            throw new ArgumentException("Veri bulunamadı");
        }
        dbContext.Products.Remove(product);
        await dbContext.SaveChangesAsync(cancellationToken);
        return "Ürün başarıyla silindi";
    }
}
