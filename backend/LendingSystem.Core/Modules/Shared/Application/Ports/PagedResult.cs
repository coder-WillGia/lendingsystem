using System;
using System.Collections.Generic;

namespace LendingSystem.Core.Modules.Shared.Application.Ports
{
    public sealed record PagedResult<T>(
        List<T> Items,
        int TotalCount,
        int Page,
        int PageSize,
        int TotalPages,
        bool HasNextPage,
        bool HasPreviousPage
    )
    {
        public static PagedResult<T> Create(List<T> items, int totalCount, int page, int pageSize)
        {
            int totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);
            bool hasNextPage = page < totalPages;
            bool hasPreviousPage = page > 1;

            return new PagedResult<T>(
                items,
                totalCount,
                page,
                pageSize,
                totalPages,
                hasNextPage,
                hasPreviousPage
            );
        }
    }
}
