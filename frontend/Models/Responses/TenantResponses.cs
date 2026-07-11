using System;
using System.Collections.Generic;

namespace LendingSystem.Frontend.Models.Responses
{
    public sealed class TenantWithAdminResponse
    {
        public Guid TenantId { get; set; }
        public string TenantName { get; set; } = string.Empty;
        public string BusinessName { get; set; } = string.Empty;
        public string Ruc { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public Guid? AdminUserId { get; set; }
        public string? AdminFullName { get; set; }
        public string? AdminEmail { get; set; }
    }

    public sealed class TenantDetailResponse
    {
        public Guid TenantId { get; set; }
        public string TenantName { get; set; } = string.Empty;
        public string BusinessName { get; set; } = string.Empty;
        public string Ruc { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public List<TenantAdminUserResponse> Admins { get; set; } = new();
        public List<TenantCollectorResponse> Collectors { get; set; } = new();
        public List<TenantCustomerResponse> Customers { get; set; } = new();
    }

    public sealed class TenantAdminUserResponse
    {
        public Guid UserId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public bool IsActive { get; set; }
    }

    public sealed class TenantCollectorResponse
    {
        public Guid CollectorId { get; set; }
        public Guid UserId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public bool IsActive { get; set; }
    }

    public sealed class PagedResponse<T>
    {
        public List<T> Items { get; set; } = new();
        public int TotalCount { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int TotalPages { get; set; }
        public bool HasNextPage { get; set; }
        public bool HasPreviousPage { get; set; }
    }

    public sealed class TenantCustomerResponse
    {
        public Guid CustomerId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public string NationalId { get; set; } = string.Empty;
    }
}
