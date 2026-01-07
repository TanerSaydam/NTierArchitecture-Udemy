namespace NTierArchitecture.Entity.Pagination;

public sealed record PaginationRequestDto(
    int PageNumber,
    int PageSize,
    string Search);
