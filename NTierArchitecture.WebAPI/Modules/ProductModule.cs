using Carter;
using NTierArchitecture.Business.Services;
using NTierArchitecture.Entity.DTOs;
using NTierArchitecture.Entity.Pagination;
using NTierArchitecture.WebAPI.Filters;
using TS.Result;

namespace NTierArchitecture.WebAPI.Modules;

public sealed class ProductModule : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder group)
    {
        var app = group
            .MapGroup("/products")
            .WithTags("Products")
            .RequireRateLimiting("fixed")
            .RequireAuthorization();

        app.MapPost(string.Empty, async (
            ProductCreateDTO request,
            ProductService service,
            CancellationToken cancellation) =>
        {
            var res = await service.CreateAsync(request, cancellation);
            return Results.Ok(res);
        })
            .Produces<Result<string>>()
            .AddEndpointFilter<ValidationFilter<ProductCreateDTO>>();

        app.MapGet("{id}", async (
            Guid id,
            ProductService service,
            CancellationToken cancellation) =>
        {
            var res = await service.GetAsync(id, cancellation);
            return Results.Ok(res);
        }).Produces<Result<ProductDto>>();

        app.MapGet(string.Empty, async (
            ProductService service,
            int pageNumber = 1,
            int pageSize = 10,
            string search = "",
            CancellationToken cancellation = default) =>
        {
            var pagReq = new PaginationRequestDto(pageNumber, pageSize, search);
            var res = await service.GetAllAsync(pagReq, cancellation);
            return Results.Ok(res);
        }).Produces<Result<List<ProductDto>>>();

        app.MapPut(string.Empty, async (
            ProductUpdateDTO request,
            ProductService service,
            CancellationToken cancellation) =>
        {
            var res = await service.UpdateAsync(request, cancellation);
            return Results.Ok(res);
        })
            .Produces<Result<string>>()
            .AddEndpointFilter<ValidationFilter<ProductUpdateDTO>>();

        app.MapDelete("{id}", async (
            Guid id,
            ProductService service,
            CancellationToken cancellation) =>
        {
            var res = await service.DeleteAsync(id, cancellation);
            return Results.Ok(res);
        })
            .Produces<Result<string>>();
    }
}
