using Mapster;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using NTierArchitecture.DataAccess.Context;
using NTierArchitecture.Entity.DTOs;
using NTierArchitecture.Entity.Models;
using TS.Result;

namespace NTierArchitecture.Business.Services;

public sealed class CategoryService(
    ApplicationDbContext dbContext,
    IMemoryCache memoryCache)
{
    public async Task<Result<string>> CreateAsync(CategoryCreateDTO request, CancellationToken cancellationToken)
    {
        bool isNameExists = await dbContext.Categories
            .AnyAsync(p => p.Name == request.Name, cancellationToken);

        if (isNameExists)
        {
            throw new ArgumentException("Bu ad daha önce kullanılmış");
        }

        Category category = request.Adapt<Category>();

        dbContext.Categories.Add(category);
        await dbContext.SaveChangesAsync(cancellationToken);
        memoryCache.Remove("categories");

        return "Kategori başaryla kaydedildi";
    }

    public async Task<Result<Category>> GetAsync(Guid id, CancellationToken cancellationToken)
    {
        Category? category = await dbContext.Categories.FindAsync(id, cancellationToken);
        if (category is null)
        {
            throw new ArgumentException("Veri bulunamadı");
        }

        return category;
    }

    public async Task<Result<List<Category>>> GetAllAsync(CancellationToken cancellationToken)
    {
        var categories = memoryCache.Get<List<Category>>("categories");
        if (categories is null)
        {
            categories = await dbContext.Categories
             .OrderBy(p => p.Name)
             .ToListAsync(cancellationToken);

            memoryCache.Set("categories", categories);
        }

        return categories;
    }

    public async Task<Result<string>> UpdateAsync(CategoryUpdateDTO request, CancellationToken cancellationToken = default)
    {
        Category? category = await dbContext.Categories.FindAsync(request.Id, cancellationToken);
        if (category is null)
        {
            throw new ArgumentException("Veri bulunamadı");
        }

        if (request.Name != category.Name)
        {
            bool isNameExists = await dbContext.Categories
                .AnyAsync(p => p.Name == request.Name, cancellationToken);
            if (isNameExists)
            {
                throw new ArgumentException("Ad daha önce kullanılmış");
            }

            request.Adapt(category);
            dbContext.Categories.Update(category);
            await dbContext.SaveChangesAsync(cancellationToken);
            memoryCache.Remove("categories");
        }

        return "Kategori başarıyla güncellendi";
    }

    public async Task<Result<string>> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        Category? category = await dbContext.Categories.FindAsync(id, cancellationToken);
        if (category is null)
        {
            throw new ArgumentException("Veri bulunamadı");
        }
        dbContext.Categories.Remove(category);
        await dbContext.SaveChangesAsync(cancellationToken);
        memoryCache.Remove("categories");

        return "Kategori başarıyla silindi";
    }
}