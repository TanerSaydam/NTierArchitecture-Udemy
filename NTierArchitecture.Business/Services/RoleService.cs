using Mapster;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using NTierArchitecture.DataAccess.Context;
using NTierArchitecture.Entity.DTOs;
using NTierArchitecture.Entity.Models;
using TS.Result;

namespace NTierArchitecture.Business.Services;

public sealed class RoleService(ApplicationDbContext dbContext, IMemoryCache memoryCache)
{
    public async Task<Result<string>> CreateAsync(RoleCreateDTO request, CancellationToken cancellationToken)
    {
        bool isNameExists = await dbContext.AppRoles
            .AnyAsync(p => p.Name == request.Name, cancellationToken);

        if (isNameExists)
        {
            throw new ArgumentException("Bu ad daha önce kullanılmış");
        }

        Role role = request.Adapt<Role>();

        dbContext.AppRoles.Add(role);
        await dbContext.SaveChangesAsync(cancellationToken);

        memoryCache.Remove("roles");

        return "Rol başaryla kaydedildi";
    }

    public async Task<Result<Role>> GetAsync(Guid id, CancellationToken cancellationToken)
    {
        Role? role = await dbContext.AppRoles.FindAsync(id, cancellationToken);
        if (role is null)
        {
            throw new ArgumentException("Veri bulunamadı");
        }

        return role;
    }

    public async Task<Result<List<Role>>> GetAllAsync(CancellationToken cancellationToken)
    {
        var roles = memoryCache.Get<List<Role>>("roles");
        if (roles is null)
        {
            roles = await dbContext.AppRoles
             .OrderBy(p => p.Name)
             .ToListAsync(cancellationToken);

            memoryCache.Set("roles", roles);
        }

        return roles;
    }

    public async Task<Result<string>> UpdateAsync(RoleUpdateDTO request, CancellationToken cancellationToken = default)
    {
        Role? role = await dbContext.AppRoles.FindAsync(request.Id, cancellationToken);
        if (role is null)
        {
            throw new ArgumentException("Veri bulunamadı");
        }

        if (request.Name != role.Name)
        {
            bool isNameExists = await dbContext.AppRoles
                .AnyAsync(p => p.Name == request.Name, cancellationToken);
            if (isNameExists)
            {
                throw new ArgumentException("Ad daha önce kullanılmış");
            }

            request.Adapt(role);
            dbContext.AppRoles.Update(role);
            await dbContext.SaveChangesAsync(cancellationToken);
        }

        memoryCache.Remove("roles");

        return "Rol başarıyla güncellendi";
    }

    public async Task<Result<string>> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        Role? role = await dbContext.AppRoles.FindAsync(id, cancellationToken);
        if (role is null)
        {
            throw new ArgumentException("Veri bulunamadı");
        }
        dbContext.AppRoles.Remove(role);
        await dbContext.SaveChangesAsync(cancellationToken);

        memoryCache.Remove("roles");

        return "Rol başarıyla silindi";
    }
}
