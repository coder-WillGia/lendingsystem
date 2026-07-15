using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using LendingSystem.Core.Modules.Customers.Domain;
using LendingSystem.Core.Modules.Customers.Application.Ports;
using LendingSystem.Infrastructure.Persistence;

namespace LendingSystem.Infrastructure.Modules.Customers.Persistence
{
    public class CustomerRepository : ICustomerRepository
    {
        private readonly ApplicationDbContext _context;

        public CustomerRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<bool> ExistsByNationalIdIncludingDeletedAsync(Guid tenantId, string nationalId, CancellationToken ct)
        {
            // Ignoramos filtros de consulta globales (como is_deleted) para validar existencia física real
            // ya que el índice único UNIQUE(tenant_id, national_id) en PostgreSQL abarca toda la tabla.
            return await _context.Set<Customer>()
                .IgnoreQueryFilters()
                .AnyAsync(c => c.TenantId == tenantId && c.NationalId == nationalId, ct);
        }

        public async Task<bool> ExistsByPhoneNumberIncludingDeletedAsync(Guid tenantId, string phoneNumber, CancellationToken ct)
        {
            return await _context.Set<Customer>()
                .IgnoreQueryFilters()
                .AnyAsync(c => c.TenantId == tenantId && c.PhoneNumber == phoneNumber, ct);
        }

        public async Task AddAsync(Customer customer, CancellationToken ct)
        {
            await _context.Set<Customer>().AddAsync(customer, ct);
        }

        public async Task<Customer?> GetByIdAsync(Guid tenantId, Guid customerId, CancellationToken ct)
        {
            return await _context.Set<Customer>()
                .FirstOrDefaultAsync(c => c.TenantId == tenantId && c.Id == customerId, ct);
        }

        public async Task<IEnumerable<Customer>> ListByTenantAsync(Guid tenantId, CancellationToken ct)
        {
            return await _context.Set<Customer>()
                .Where(c => c.TenantId == tenantId)
                .ToListAsync(ct);
        }

        public void Update(Customer customer)
        {
            _context.Set<Customer>().Update(customer);
        }

        public async Task<bool> ExistsActiveByIdAsync(Guid tenantId, Guid customerId, CancellationToken ct)
        {
            return await _context.Set<Customer>()
                .AnyAsync(c => c.TenantId == tenantId && c.Id == customerId && c.IsActive && !c.IsDeleted, ct);
        }

        public async Task<(List<Customer> Items, int TotalCount)> ListByTenantPagedAsync(Guid tenantId, int page, int pageSize, CancellationToken ct)
        {
            var baseQuery = _context.Set<Customer>()
                .Where(c => c.TenantId == tenantId && !c.IsDeleted);

            var totalCount = await baseQuery.CountAsync(ct);

            var items = await baseQuery
                .OrderBy(c => c.Name)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(ct);

            return (items, totalCount);
        }

        public async Task<Customer?> GetByNationalIdIncludingDeletedAsync(Guid tenantId, string nationalId, CancellationToken ct)
        {
            return await _context.Set<Customer>()
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(c => c.TenantId == tenantId && c.NationalId == nationalId, ct);
        }

        public async Task<Customer?> GetByPhoneNumberIncludingDeletedAsync(Guid tenantId, string phoneNumber, CancellationToken ct)
        {
            return await _context.Set<Customer>()
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(c => c.TenantId == tenantId && c.PhoneNumber == phoneNumber, ct);
        }

        public async Task<(List<NearbyCustomerDetail> Items, int TotalCount)> GetNearbyCustomersWithActiveLoansAsync(
            Guid tenantId,
            Guid? currentCollectorId,
            double latitude,
            double longitude,
            double? radiusInMeters,
            int page,
            int pageSize,
            CancellationToken ct)
        {
            var items = new List<NearbyCustomerDetail>();
            var connection = _context.Database.GetDbConnection();
            
            using (var command = connection.CreateCommand())
            {
                command.CommandText = @"
                    SELECT sub.id, 
                           sub.name, 
                           sub.national_id, 
                           sub.phone_number, 
                           sub.address, 
                           sub.latitude, 
                           sub.longitude,
                           sub.distance_in_meters,
                           sub.active_loans_count,
                           sub.total_debt,
                           sub.is_reserved_by_me
                    FROM (
                        SELECT c.id, 
                               c.name, 
                               c.national_id, 
                               c.phone_number, 
                               c.address, 
                               c.latitude, 
                               c.longitude,
                               (6371000 * acos(
                                   LEAST(1.0, GREATEST(-1.0, 
                                       cos(radians(@CollectorLatitude)) * cos(radians(c.latitude)) * cos(radians(c.longitude) - radians(@CollectorLongitude)) + 
                                       sin(radians(@CollectorLatitude)) * sin(radians(c.latitude))
                                   ))
                               )) AS distance_in_meters,
                               (SELECT COUNT(*) FROM loans l WHERE l.customer_id = c.id AND l.status IN ('Active', 'Overdue') AND l.is_deleted = false) as active_loans_count,
                               (SELECT COALESCE(SUM(l.outstanding_balance), 0) FROM loans l WHERE l.customer_id = c.id AND l.status IN ('Active', 'Overdue') AND l.is_deleted = false) as total_debt,
                               (EXISTS (
                                   SELECT 1 FROM customer_reservations r
                                   WHERE r.customer_id = c.id
                                     AND r.expires_at > NOW()
                                     AND CAST(@CurrentCollectorId AS uuid) IS NOT NULL
                                     AND r.collector_id = CAST(@CurrentCollectorId AS uuid)
                               )) AS is_reserved_by_me
                        FROM customers c
                        WHERE c.tenant_id = @TenantId
                          AND c.is_active = true
                          AND c.is_deleted = false
                          AND EXISTS (
                              SELECT 1 FROM loans l 
                              WHERE l.customer_id = c.id 
                                AND l.status IN ('Active', 'Overdue') 
                                AND l.is_deleted = false
                          )
                          AND NOT EXISTS (
                              SELECT 1 FROM customer_reservations r
                              WHERE r.customer_id = c.id
                                AND r.expires_at > NOW()
                                AND (CAST(@CurrentCollectorId AS uuid) IS NULL OR r.collector_id != CAST(@CurrentCollectorId AS uuid))
                          )
                    ) sub
                    WHERE (@RadiusInMeters IS NULL OR sub.distance_in_meters <= @RadiusInMeters)
                    ORDER BY sub.distance_in_meters ASC";

                var latParam = command.CreateParameter();
                latParam.ParameterName = "@CollectorLatitude";
                latParam.Value = latitude;
                command.Parameters.Add(latParam);

                var lonParam = command.CreateParameter();
                lonParam.ParameterName = "@CollectorLongitude";
                lonParam.Value = longitude;
                command.Parameters.Add(lonParam);

                var tenantParam = command.CreateParameter();
                tenantParam.ParameterName = "@TenantId";
                tenantParam.Value = tenantId;
                command.Parameters.Add(tenantParam);

                var radParam = command.CreateParameter();
                radParam.ParameterName = "@RadiusInMeters";
                radParam.Value = (object)radiusInMeters ?? DBNull.Value;
                command.Parameters.Add(radParam);

                var collParam = command.CreateParameter();
                collParam.ParameterName = "@CurrentCollectorId";
                collParam.Value = (object)currentCollectorId ?? DBNull.Value;
                command.Parameters.Add(collParam);

                bool wasOpen = connection.State == System.Data.ConnectionState.Open;
                if (!wasOpen) await connection.OpenAsync(ct);

                try
                {
                    using (var reader = await command.ExecuteReaderAsync(ct))
                    {
                        while (await reader.ReadAsync(ct))
                        {
                            items.Add(new NearbyCustomerDetail(
                                CustomerId: reader.GetGuid(0),
                                FullName: reader.GetString(1),
                                NationalId: reader.GetString(2),
                                PhoneNumber: reader.GetString(3),
                                Address: reader.IsDBNull(4) ? string.Empty : reader.GetString(4),
                                Latitude: reader.GetDouble(5),
                                Longitude: reader.GetDouble(6),
                                DistanceInMeters: reader.GetDouble(7),
                                ActiveLoansCount: reader.GetInt32(8),
                                TotalOutstandingBalance: reader.GetDecimal(9),
                                IsReservedByMe: reader.GetBoolean(10)
                            ));
                        }
                    }
                }
                finally
                {
                    if (!wasOpen) await connection.CloseAsync();
                }
            }

            var totalCount = items.Count;
            var pagedItems = items.Skip((page - 1) * pageSize).Take(pageSize).ToList();
            return (pagedItems, totalCount);
        }

        public async Task<CustomerReservation?> GetActiveReservationAsync(Guid tenantId, Guid customerId, CancellationToken ct)
        {
            return await _context.CustomerReservations
                .FirstOrDefaultAsync(r => r.TenantId == tenantId && r.CustomerId == customerId && r.ExpiresAt > DateTime.UtcNow, ct);
        }

        public async Task<CustomerReservation?> GetActiveReservationForCollectorAsync(Guid tenantId, Guid collectorId, CancellationToken ct)
        {
            return await _context.CustomerReservations
                .FirstOrDefaultAsync(r => r.TenantId == tenantId && r.CollectorId == collectorId && r.ExpiresAt > DateTime.UtcNow, ct);
        }

        public async Task<CustomerReservation?> GetRecentReservationForCollectorAsync(Guid tenantId, Guid collectorId, CancellationToken ct)
        {
            var limitTime = DateTime.UtcNow.AddMinutes(-15);
            return await _context.CustomerReservations
                .Where(r => r.TenantId == tenantId && r.CollectorId == collectorId && r.ExpiresAt > limitTime)
                .OrderByDescending(r => r.ExpiresAt)
                .FirstOrDefaultAsync(ct);
        }

        public async Task<ActiveRouteDetail?> GetActiveRouteForCollectorAsync(Guid tenantId, Guid collectorId, CancellationToken ct)
        {
            // 1. Buscar si hay una reserva activa (no expirada) asociada al cobrador
            var activeReservation = await _context.CustomerReservations
                .Where(r => r.TenantId == tenantId && r.CollectorId == collectorId && r.ExpiresAt > DateTime.UtcNow)
                .OrderByDescending(r => r.ExpiresAt)
                .FirstOrDefaultAsync(ct);

            if (activeReservation == null)
            {
                return null;
            }

            // 2. Buscar los datos personales del cliente reservado
            var customer = await _context.Customers
                .Where(c => c.TenantId == tenantId && c.Id == activeReservation.CustomerId)
                .FirstOrDefaultAsync(ct);

            if (customer == null)
            {
                return null;
            }

            // 3. Obtener préstamos activos u atrasados del cliente para totalizar saldos y contadores
            var loans = await _context.Loans
                .Where(l => l.CustomerId == customer.Id && (l.Status == LendingSystem.Core.Modules.Loans.Domain.Enums.LoanStatus.Active || l.Status == LendingSystem.Core.Modules.Loans.Domain.Enums.LoanStatus.Overdue) && !l.IsDeleted)
                .ToListAsync(ct);

            return new ActiveRouteDetail
            {
                CustomerId = customer.Id,
                FullName = customer.Name,
                PhoneNumber = customer.PhoneNumber,
                Address = customer.Address,
                Latitude = customer.Location?.Latitude ?? 0.0,
                Longitude = customer.Location?.Longitude ?? 0.0,
                ExpiresAt = activeReservation.ExpiresAt,
                ActiveLoansCount = loans.Count,
                TotalOutstandingBalance = loans.Sum(l => l.OutstandingBalance)
            };
        }

        public async Task AddReservationAsync(CustomerReservation reservation, CancellationToken ct)
        {
            await _context.CustomerReservations.AddAsync(reservation, ct);
        }

        public void DeleteReservation(CustomerReservation reservation)
        {
            _context.CustomerReservations.Remove(reservation);
        }
    }
}
