using Carter;
using NTierArchitecture.Business.Services;
using NTierArchitecture.Entity.DTOs;
using NTierArchitecture.Entity.Models;
using NTierArchitecture.Entity.Pagination;
using NTierArchitecture.WebAPI.Filters;
using TS.Result;

namespace NTierArchitecture.WebAPI.Modules;

public sealed class UserModule : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder group)
    {
        var app = group
            .MapGroup("/users")
            .WithTags("Users")
            .RequireRateLimiting("fixed")
            .RequireAuthorization();

        app.MapPost(string.Empty, async (
            UserCreateDTO request,
            UserService service,
            CancellationToken cancellation) =>
        {
            var res = await service.CreateAsync(request, cancellation);
            return Results.Ok(res);
        })
            .Produces<Result<string>>()
            .AddEndpointFilter<ValidationFilter<UserCreateDTO>>();

        app.MapGet("{id}", async (
            Guid id,
            UserService service,
            CancellationToken cancellation) =>
        {
            var res = await service.GetAsync(id, cancellation);
            return Results.Ok(res);
        }).Produces<Result<User>>();

        app.MapGet(string.Empty, async (
            UserService service,
            int pageNumber = 1,
            int pageSize = 10,
            string search = "",
            CancellationToken cancellation = default) =>
        {
            var pagReq = new PaginationRequestDto(pageNumber, pageSize, search);
            var res = await service.GetAllAsync(pagReq, cancellation);
            return Results.Ok(res);
        }).Produces<Result<List<User>>>();

        app.MapPut(string.Empty, async (
            UserUpdateDTO request,
            UserService service,
            CancellationToken cancellation) =>
        {
            var res = await service.UpdateAsync(request, cancellation);
            return Results.Ok(res);
        })
            .Produces<Result<string>>()
            .AddEndpointFilter<ValidationFilter<UserUpdateDTO>>();

        app.MapDelete("{id}", async (
            Guid id,
            UserService service,
            CancellationToken cancellation) =>
        {
            var res = await service.DeleteAsync(id, cancellation);
            return Results.Ok(res);
        })
            .Produces<Result<string>>();
    }
}
