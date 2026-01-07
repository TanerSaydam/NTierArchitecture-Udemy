using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using NTierArchitecture.Business.Abstractions;
using NTierArchitecture.Entity.DTOs;
using NTierArchitecture.Entity.Models;
using NTierArchitecture.Entity.Pagination;
using TS.Result;

namespace NTierArchitecture.Business.Services;

public sealed class UserService(
    UserManager<User> userManager)
{
    public async Task<Result<string>> CreateAsync(UserCreateDTO request, CancellationToken cancellationToken)
    {
        bool isEmailExists = await userManager.Users
            .AnyAsync(p => p.Email == request.Email, cancellationToken);

        if (isEmailExists)
        {
            throw new ArgumentException("Bu email daha önce kullanılmış");
        }

        User user = User.Create(request.FirstName, request.LastName, request.UserName, request.Email);

        var result = await userManager.CreateAsync(user, request.Password);
        if (!result.Succeeded)
        {
            throw new ArgumentException(result.Errors.Select(s => s.Description).First());
        }
        return "Kullanıcı başarıyla kaydedildi";
    }

    public async Task<Result<User>> GetAsync(Guid id, CancellationToken cancellationToken)
    {
        User? user = await userManager.FindByIdAsync(id.ToString());
        if (user is null)
        {
            throw new ArgumentException("Veri bulunamadı");
        }

        return user;
    }

    public async Task<Result<PaginationResponseDto<User>>> GetAllAsync(PaginationRequestDto request, CancellationToken cancellationToken)
    {
        var res = await userManager.Users
            .Where(p => p.FullName.Contains(request.Search) || p.Email!.Contains(request.Search))
            .OrderBy(p => p.FullName)
            .Pagination(request, cancellationToken);

        return res;
    }

    public async Task<Result<string>> UpdateAsync(UserUpdateDTO request, CancellationToken cancellationToken = default)
    {
        User? user = await userManager.FindByIdAsync(request.Id.ToString());
        if (user is null)
        {
            throw new ArgumentException("Veri bulunamadı");
        }

        user.Update(request.FirstName, request.LastName, request.UserName, request.Email);
        var result = await userManager.UpdateAsync(user);
        if (!result.Succeeded)
        {
            throw new ArgumentException(result.Errors.Select(s => s.Description).First());
        }
        return "Kullanıcı başarıyla güncellendi";
    }

    public async Task<Result<string>> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        User? user = await userManager.FindByIdAsync(id.ToString());
        if (user is null)
        {
            throw new ArgumentException("Veri bulunamadı");
        }

        if (user.IsDeleted)
        {
            var result = await userManager.DeleteAsync(user);
            if (!result.Succeeded)
            {
                throw new ArgumentException(result.Errors.Select(s => s.Description).First());
            }
        }
        else
        {
            user.Delete();
            var result = await userManager.UpdateAsync(user);
            if (!result.Succeeded)
            {
                throw new ArgumentException(result.Errors.Select(s => s.Description).First());
            }
        }

        return "Kullanıcı başarıyla silindi";
    }
}
