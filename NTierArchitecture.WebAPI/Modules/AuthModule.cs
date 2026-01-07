using Carter;
using NTierArchitecture.Business.Services;
using TS.Result;

namespace NTierArchitecture.WebAPI.Modules;

public sealed class AuthModule : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder group)
    {
        var app = group.MapGroup("auth").WithTags("Auth").RequireRateLimiting("auth-fixed");

        app.MapPost("login", async (
            string userName,
            string password,
            AuthService authService,
            CancellationToken cancellationToken) =>
        {
            var res = await authService.LoginAsync(userName, password, cancellationToken);
            return Results.Ok(res);
        })
            .Produces<Result<string>>();
    }
}
