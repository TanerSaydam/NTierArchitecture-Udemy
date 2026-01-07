using Carter;
using NTierArchitecture.Business.Services;
using NTierArchitecture.Entity.DTOs;
using NTierArchitecture.Entity.Models;
using NTierArchitecture.WebAPI.Filters;
using TS.Result;

namespace NTierArchitecture.WebAPI.Modules;

public sealed class CategoryModule : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder group)
    {
        var app = group
            .MapGroup("/categories")
            .WithTags("Categories")
            .RequireRateLimiting("fixed")
            .RequireAuthorization();

        app.MapPost(string.Empty, async (
            CategoryCreateDTO request,
            CategoryService service,
            CancellationToken cancellation) =>
        {
            var res = await service.CreateAsync(request, cancellation);
            return Results.Ok(res);
        })
            .Produces<Result<string>>()
            .AddEndpointFilter<ValidationFilter<CategoryCreateDTO>>();

        app.MapGet("{id}", async (
            Guid id,
            CategoryService service,
            CancellationToken cancellation) =>
        {
            var res = await service.GetAsync(id, cancellation);
            return Results.Ok(res);
        })
            .Produces<Result<Category>>();

        app.MapGet(string.Empty, async (
            CategoryService service,
            CancellationToken cancellation) =>
        {
            var res = await service.GetAllAsync(cancellation);
            return Results.Ok(res);
        })
            .Produces<Result<List<Category>>>();
        //.RequireRoleFromDb("Admin");

        app.MapPut(string.Empty, async (
            CategoryUpdateDTO request,
            CategoryService service,
            CancellationToken cancellation) =>
        {
            var res = await service.UpdateAsync(request, cancellation);
            return Results.Ok(res);
        })
            .Produces<Result<string>>()
            .AddEndpointFilter<ValidationFilter<CategoryUpdateDTO>>();

        app.MapDelete("{id}", async (
            Guid id,
            CategoryService service,
            CancellationToken cancellation) =>
        {
            var res = await service.DeleteAsync(id, cancellation);
            return Results.Ok(res);
        })
            .Produces<Result<string>>();
    }
}