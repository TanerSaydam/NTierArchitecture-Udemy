using Mapster;
using NTierArchitecture.DataAccess.Context;
using NTierArchitecture.Entity.DTOs;
using NTierArchitecture.Entity.Models;
using TS.Result;

namespace NTierArchitecture.Business.Services;

public sealed class UserRoleService(ApplicationDbContext dbContext)
{
    public async Task<Result<string>> CreateAsync(UserRoleCreateDTO request, CancellationToken cancellationToken)
    {
        UserRole userRole = request.Adapt<UserRole>();

        dbContext.AppUserRoles.Add(userRole);
        await dbContext.SaveChangesAsync(cancellationToken);

        return "Kullanıcı rolü başaryla kaydedildi";
    }

    public async Task<Result<string>> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        UserRole? userRole = await dbContext.AppUserRoles.FindAsync(id, cancellationToken);
        if (userRole is null)
        {
            throw new ArgumentException("Veri bulunamadı");
        }
        dbContext.AppUserRoles.Remove(userRole);
        await dbContext.SaveChangesAsync(cancellationToken);
        return "Kullanıcı rolü başarıyla silindi";
    }
}