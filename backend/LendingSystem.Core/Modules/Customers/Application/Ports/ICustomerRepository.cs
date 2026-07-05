using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using LendingSystem.Core.Modules.Customers.Domain;

namespace LendingSystem.Core.Modules.Customers.Application.Ports
{
    public interface ICustomerRepository
    {
        /// <summary>
        /// Determina si ya existe un cliente con el mismo documento dentro de la empresa,
        /// incluyendo aquellos que estén eliminados lógicamente (soft-delete).
        /// </summary>
        Task<bool> ExistsByNationalIdIncludingDeletedAsync(Guid tenantId, string nationalId, CancellationToken ct);
        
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
    }
}
