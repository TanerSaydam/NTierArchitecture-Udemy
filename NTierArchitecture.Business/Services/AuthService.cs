using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using NTierArchitecture.Business.Auth;
using NTierArchitecture.DataAccess.Context;
using NTierArchitecture.Entity.Models;
using TS.Result;

namespace NTierArchitecture.Business.Services;

public sealed class AuthService(
    UserManager<User> userManager,
    JwtProvider jwtProvider,
    ApplicationDbContext dbContext
    )
{
    public async Task<Result<string>> LoginAsync(string userName, string password, CancellationToken cancellationToken)
    {
        var user = await userManager.FindByNameAsync(userName);
        if (user == null)
        {
            throw new ArgumentException("Kullanıcı adı ya da şifre yanlış");
        }

        var result = await userManager.CheckPasswordAsync(user, password);
        if (!result)
        {
            throw new ArgumentException("Kullanıcı adı ya da şifre yanlış");
        }

        var roles = await dbContext.AppUserRoles.Where(p => p.UserId == user.Id)
            .LeftJoin(dbContext.AppRoles, m => m.RoleId, m => m.Id, (userRole, role) => role)
            .Select(s => s!.Name)
            .ToListAsync(cancellationToken);

        var token = jwtProvider.CreateToken(user, roles!);
        return token;
    }
}