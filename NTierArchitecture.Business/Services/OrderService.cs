using Mapster;
using Microsoft.EntityFrameworkCore;
using NTierArchitecture.Business.Abstractions;
using NTierArchitecture.DataAccess.Context;
using NTierArchitecture.Entity.DTOs;
using NTierArchitecture.Entity.Models;
using NTierArchitecture.Entity.Pagination;
using TS.Result;

namespace NTierArchitecture.Business.Services;

public sealed class OrderService(ApplicationDbContext dbContext)
{
    public async Task<Result<string>> CreateAsync(OrderCreateDTO request, CancellationToken cancellationToken)
    {
        Order order = request.Adapt<Order>();

        dbContext.Orders.Add(order);
        await dbContext.SaveChangesAsync(cancellationToken);
        return "Sipariş başarıyla oluşturuldu";
    }

    public async Task<Result<OrderDto>> GetAsync(Guid id, CancellationToken cancellationToken)
    {
        OrderDto? order = await dbContext.Orders
            .Where(p => p.Id == id)
            .LeftJoin(dbContext.Products, m => m.ProductId, m => m.Id, (order, product) => new { order, product })
            .LeftJoin(dbContext.Users, m => m.order.CreatedUserId, m => m.Id, (entity, user) => new { order = entity.order, product = entity.product, createdUser = user })
            .LeftJoin(dbContext.Users, m => m.order.UpdatedUserId, m => m.Id, (entity, user) => new { order = entity.order, product = entity.product, createdUser = entity.createdUser, updatedUser = user })
            .Select(s => new OrderDto
            {
                Id = s.order.Id,
                ProductId = s.order.ProductId,
                OrderDate = s.order.OrderDate,
                ProductName = s.product!.Name,
                Quantity = s.order.Quantity,
                CreatedAt = s.product.CreatedAt,
                CreatedUserId = s.product.CreatedUserId,
                CreatedUserName = s.createdUser!.FullName,
                UpdatedAt = s.product.UpdatedAt,
                UpdatedUserId = s.product.UpdatedUserId,
                UpdatedUserName = s.product.UpdatedAt == null ? null : s.updatedUser!.FullName,
                IsDeleted = s.product.IsDeleted,
                DeletedAt = s.product.DeletedAt,
                DeletedUserId = s.product.DeletedUserId,
                DeletedUserName = ""
            })
            .FirstOrDefaultAsync(cancellationToken);
        if (order is null)
        {
            throw new ArgumentException("Veri bulunamadı");
        }

        return order;
    }

    public async Task<Result<PaginationResponseDto<OrderDto>>> GetAllAsync(PaginationRequestDto request, CancellationToken cancellationToken)
    {
        var res = await dbContext.Orders
            .LeftJoin(dbContext.Products, m => m.ProductId, m => m.Id, (order, product) => new { order, product })
            .LeftJoin(dbContext.Users, m => m.order.CreatedUserId, m => m.Id, (entity, user) => new { order = entity.order, product = entity.product, createdUser = user })
            .LeftJoin(dbContext.Users, m => m.order.UpdatedUserId, m => m.Id, (entity, user) => new { order = entity.order, product = entity.product, createdUser = entity.createdUser, updatedUser = user })
            .Select(s => new OrderDto
            {
                Id = s.order.Id,
                ProductId = s.order.ProductId,
                OrderDate = s.order.OrderDate,
                ProductName = s.product!.Name,
                Quantity = s.order.Quantity,
                CreatedAt = s.product.CreatedAt,
                CreatedUserId = s.product.CreatedUserId,
                CreatedUserName = s.createdUser!.FullName,
                UpdatedAt = s.product.UpdatedAt,
                UpdatedUserId = s.product.UpdatedUserId,
                UpdatedUserName = s.product.UpdatedAt == null ? null : s.updatedUser!.FullName,
                IsDeleted = s.product.IsDeleted,
                DeletedAt = s.product.DeletedAt,
                DeletedUserId = s.product.DeletedUserId,
                DeletedUserName = ""
            })
            .OrderByDescending(p => p.OrderDate)
            .Pagination(request, cancellationToken);

        return res;
    }

    public async Task<Result<string>> UpdateAsync(OrderUpdateDTO request, CancellationToken cancellationToken = default)
    {
        Order? order = await dbContext.Orders.FindAsync(request.Id, cancellationToken);
        if (order is null)
        {
            throw new ArgumentException("Veri bulunamadı");
        }

        request.Adapt(order);
        dbContext.Orders.Update(order);
        await dbContext.SaveChangesAsync(cancellationToken);
        return "Sipariş başarıyla güncellendi";
    }

    public async Task<Result<string>> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        Order? order = await dbContext.Orders.FindAsync(id, cancellationToken);
        if (order is null)
        {
            throw new ArgumentException("Veri bulunamadı");
        }
        dbContext.Orders.Remove(order);
        await dbContext.SaveChangesAsync(cancellationToken);
        return "Sipariş başarıyla silindi";
    }
}