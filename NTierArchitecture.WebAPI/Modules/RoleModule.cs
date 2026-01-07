using Carter;
using NTierArchitecture.Business.Services;
using NTierArchitecture.Entity.DTOs;
using NTierArchitecture.Entity.Models;
using NTierArchitecture.WebAPI.Filters;
using TS.Result;

namespace NTierArchitecture.WebAPI.Modules;

public sealed class RoleModule : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder group)
    {
        var app = group
            .MapGroup("/roles")
            .WithTags("Roles")
            .RequireRateLimiting("fixed")
            .RequireAuthorization();

        app.MapPost(string.Empty, async (
            RoleCreateDTO request,
            RoleService service,
            CancellationToken cancellation) =>
        {
            var res = await service.CreateAsync(request, cancellation);
            return Results.Ok(res);
        })
            .Produces<Result<string>>()
            .AddEndpointFilter<ValidationFilter<RoleCreateDTO>>();

        app.MapGet("{id}", async (
            Guid id,
            RoleService service,
            CancellationToken cancellation) =>
        {
            var res = await service.GetAsync(id, cancellation);
            return Results.Ok(res);
        }).Produces<Result<Role>>();

        app.MapGet(string.Empty, async (
            RoleService service,
            CancellationToken cancellation) =>
        {
            var res = await service.GetAllAsync(cancellation);
            return Results.Ok(res);
        }).Produces<Result<List<Role>>>();

        app.MapPut(string.Empty, async (
            RoleUpdateDTO request,
            RoleService service,
            CancellationToken cancellation) =>
        {
            var res = await service.UpdateAsync(request, cancellation);
            return Results.Ok(res);
        })
            .Produces<Result<string>>()
            .AddEndpointFilter<ValidationFilter<RoleUpdateDTO>>();

        app.MapDelete("{id}", async (
            Guid id,
            RoleService service,
            CancellationToken cancellation) =>
        {
            var res = await service.DeleteAsync(id, cancellation);
            return Results.Ok(res);
        })
            .Produces<Result<string>>();
    }
}