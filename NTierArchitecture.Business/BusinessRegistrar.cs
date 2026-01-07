using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using NTierArchitecture.Business.Auth;
using NTierArchitecture.Business.Services;

namespace NTierArchitecture.Business;

public static class BusinessRegistrar
{
    public static void AddBusiness(this IServiceCollection services)
    {
        services.AddMemoryCache();
        services.AddTransient<CategoryService>();
        services.AddTransient<ProductService>();
        services.AddTransient<OrderService>();
        services.AddTransient<UserService>();
        services.AddTransient<AuthService>();
        services.AddTransient<JwtProvider>();
        services.AddTransient<RoleService>();
        services.AddTransient<UserRoleService>();
        services.AddValidatorsFromAssembly(typeof(BusinessRegistrar).Assembly);
    }
}