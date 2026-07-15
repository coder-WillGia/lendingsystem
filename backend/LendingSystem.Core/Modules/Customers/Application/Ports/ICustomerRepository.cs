using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using LendingSystem.Core.Modules.Customers.Domain;

namespace LendingSystem.Core.Modules.Customers.Application.Ports
{
    public interface ICustomerRepository
    {
        Task<bool> ExistsByNationalIdIncludingDeletedAsync(Guid tenantId, string nationalId, CancellationToken ct);

        /// <summary>
        /// Determina si ya existe un cliente con el mismo número telefónico dentro de la empresa,
        /// incluyendo aquellos que estén eliminados lógicamente.
        /// </summary>
        Task<bool> ExistsByPhoneNumberIncludingDeletedAsync(Guid tenantId, string phoneNumber, CancellationToken ct);
        
        /// <summary>
        /// Agrega un nuevo cliente al contexto de persistencia.
        /// </summary>
        Task AddAsync(Customer customer, CancellationToken ct);
        
        /// <summary>
        /// Obtiene un cliente por su ID y el TenantId del contexto.
        /// </summary>
        Task<Customer?> GetByIdAsync(Guid tenantId, Guid customerId, CancellationToken ct);
        
        /// <summary>
        /// Retorna la lista de clientes activos de la empresa.
        /// </summary>
        Task<IEnumerable<Customer>> ListByTenantAsync(Guid tenantId, CancellationToken ct);
        
        /// <summary>
        /// Marca la entidad para ser actualizada en la base de datos.
        /// </summary>
        void Update(Customer customer);

        /// <summary>
        /// Determina si un cliente existe y está activo para operaciones de préstamo.
        /// </summary>
        Task<bool> ExistsActiveByIdAsync(Guid tenantId, Guid customerId, CancellationToken ct);

        Task<(List<Customer> Items, int TotalCount)> ListByTenantPagedAsync(Guid tenantId, int page, int pageSize, CancellationToken ct);

        Task<Customer?> GetByNationalIdIncludingDeletedAsync(Guid tenantId, string nationalId, CancellationToken ct);
        
        Task<Customer?> GetByPhoneNumberIncludingDeletedAsync(Guid tenantId, string phoneNumber, CancellationToken ct);

        Task<(List<NearbyCustomerDetail> Items, int TotalCount)> GetNearbyCustomersWithActiveLoansAsync(
            Guid tenantId,
            Guid? currentCollectorId,
            double latitude,
            double longitude,
            double? radiusInMeters,
            int page,
            int pageSize,
            CancellationToken ct
        );

        Task<CustomerReservation?> GetActiveReservationAsync(Guid tenantId, Guid customerId, CancellationToken ct);
        Task<CustomerReservation?> GetActiveReservationForCollectorAsync(Guid tenantId, Guid collectorId, CancellationToken ct);
        Task<CustomerReservation?> GetRecentReservationForCollectorAsync(Guid tenantId, Guid collectorId, CancellationToken ct);
        Task<ActiveRouteDetail?> GetActiveRouteForCollectorAsync(Guid tenantId, Guid collectorId, CancellationToken ct);
        Task AddReservationAsync(CustomerReservation reservation, CancellationToken ct);
        void DeleteReservation(CustomerReservation reservation);
    }
}
