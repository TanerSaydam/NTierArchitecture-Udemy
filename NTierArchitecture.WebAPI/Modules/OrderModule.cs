using Carter;
using NTierArchitecture.Business.Services;
using NTierArchitecture.Entity.DTOs;
using NTierArchitecture.Entity.Pagination;
using NTierArchitecture.WebAPI.Filters;
using TS.Result;

namespace NTierArchitecture.WebAPI.Modules;

public sealed class OrderModule : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder group)
    {
        var app = group
            .MapGroup("/orders")
            .WithTags("Orders")
            .RequireRateLimiting("fixed")
            .RequireAuthorization();

        app.MapPost(string.Empty, async (
            OrderCreateDTO request,
            OrderService service,
            CancellationToken cancellation) =>
        {
            var res = await service.CreateAsync(request, cancellation);
            return Results.Ok(res);
        })
            .Produces<Result<string>>()
            .AddEndpointFilter<ValidationFilter<OrderCreateDTO>>();

        app.MapGet("{id}", async (
            Guid id,
            OrderService service,
            CancellationToken cancellation) =>
        {
            var res = await service.GetAsync(id, cancellation);
            return Results.Ok(res);
        }).Produces<Result<OrderDto>>();

        app.MapGet(string.Empty, async (
            OrderService service,
            int pageNumber = 1,
            int pageSize = 10,
            string search = "",
            CancellationToken cancellation = default) =>
        {
            var pagRes = new PaginationRequestDto(pageNumber, pageSize, search);
            var res = await service.GetAllAsync(pagRes, cancellation);
            return Results.Ok(res);
        }).Produces<Result<List<OrderDto>>>();

        app.MapPut(string.Empty, async (
            OrderUpdateDTO request,
            OrderService service,
            CancellationToken cancellation) =>
        {
            var res = await service.UpdateAsync(request, cancellation);
            return Results.Ok(res);
        })
            .Produces<Result<string>>()
            .AddEndpointFilter<ValidationFilter<OrderUpdateDTO>>();

        app.MapDelete("{id}", async (
            Guid id,
            OrderService service,
            CancellationToken cancellation) =>
        {
            var res = await service.DeleteAsync(id, cancellation);
            return Results.Ok(res);
        })
            .Produces<Result<string>>();
    }
}