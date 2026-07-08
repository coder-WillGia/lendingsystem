using System;
using System.Threading.Tasks;
using LendingSystem.Core.Modules.Auth.Domain.Entities;

using System.Collections.Generic;

namespace LendingSystem.Core.Modules.Auth.Domain.Repositories
{
    public interface ITenantRepository
    {
        Task AddAsync(Tenant tenant);
        Task<bool> ExistsByRucAsync(string ruc);
        Task<Tenant?> FindByIdAsync(Guid id);
        Task<List<TenantWithAdminDto>> FindAllWithAdminsAsync();
        Task<TenantDetailDto?> FindDetailWithAdminsAsync(Guid id);
    }

    public sealed record TenantWithAdminDto(
        Guid TenantId,
        string TenantName,
        string BusinessName,
        string Ruc,
        bool IsActive,
        System.DateTime CreatedAt,
        Guid? AdminUserId,
        string? AdminFullName,
        string? AdminEmail
    );

    public sealed record TenantDetailDto(
        Guid TenantId,
        string TenantName,
        string BusinessName,
        string Ruc,
        bool IsActive,
        System.DateTime CreatedAt,
        List<TenantAdminUserDto> Admins,
        List<TenantCollectorDto> Collectors,
        List<TenantCustomerDto> Customers
    );

    public sealed record TenantAdminUserDto(
        Guid UserId,
        string FullName,
        string Email,
        bool IsActive
    );

    public sealed record TenantCollectorDto(
        Guid CollectorId,
        Guid UserId,
        string FullName,
        string Email,
        string PhoneNumber,
        bool IsActive
    );

    public sealed record TenantCustomerDto(
        Guid CustomerId,
        string FullName,
        string DocumentNumber,
        string? PhoneNumber,
        bool IsActive
    );
}
