using Microsoft.EntityFrameworkCore;
using NTierArchitecture.Entity.Pagination;

namespace NTierArchitecture.Business.Abstractions;

public static class PaginationExtensions
{
    public static async Task<PaginationResponseDto<T>> Pagination<T>(
        this IQueryable<T> data,
        PaginationRequestDto request,
        CancellationToken cancellationToken)
    {
        var list = await data
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToListAsync(cancellationToken);

        var res = new PaginationResponseDto<T>();
        res.Data = list;
        res.PageNumber = request.PageNumber;
        res.PageSize = request.PageSize;
        var totalCount = data.Count();
        var totalPageRes = Convert.ToDecimal(totalCount / request.PageSize);
        res.TotalPageCount = Math.Floor(totalPageRes);

        return res;
    }
}
