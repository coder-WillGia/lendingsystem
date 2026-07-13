using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using LendingSystem.Core.Modules.Dashboard.Domain.Models;
using LendingSystem.Core.Modules.Dashboard.Domain.Repositories;
using LendingSystem.Core.Modules.Loans.Domain.Enums;
using LendingSystem.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace LendingSystem.Infrastructure.Modules.Dashboard.Persistence
{
    public class DashboardRepository : IDashboardRepository
    {
        private readonly ApplicationDbContext _context;

        public DashboardRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<DashboardSummary> GetSummaryAsync(Guid tenantId, CancellationToken cancellationToken)
        {
            // Obtener la zona horaria de Lima (UTC-5) con fallback seguro si el sistema no tiene tzdata
            TimeZoneInfo peruZone;
            try
            {
                peruZone = TimeZoneInfo.FindSystemTimeZoneById("SA Pacific Standard Time");
            }
            catch (TimeZoneNotFoundException)
            {
                try
                {
                    peruZone = TimeZoneInfo.FindSystemTimeZoneById("America/Lima");
                }
                catch (TimeZoneNotFoundException)
                {
                    // Fallback a un Offset de UTC-5 (Hora de Perú) si no hay base de datos de zonas horarias instalada
                    peruZone = TimeZoneInfo.CreateCustomTimeZone("PET", TimeSpan.FromHours(-5), "Peru Time", "Peru Time");
                }
            }

            var localNow = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, peruZone);
            var localStartOfToday = new DateTime(localNow.Year, localNow.Month, localNow.Day, 0, 0, 0, DateTimeKind.Unspecified);
            var startOfTodayUtc = TimeZoneInfo.ConvertTimeToUtc(localStartOfToday, peruZone);
            var endOfTodayUtc = startOfTodayUtc.AddDays(1);

            var startOfMonth = new DateTime(localNow.Year, localNow.Month, 1, 0, 0, 0, DateTimeKind.Unspecified);
            var startOfMonthUtc = TimeZoneInfo.ConvertTimeToUtc(startOfMonth, peruZone);
            var endOfMonthUtc = startOfMonthUtc.AddMonths(1);

            // 1. Total Prestado (Suma del capital de préstamos no eliminados en el mes actual)
            var totalLentThisMonth = await _context.Loans
                .Where(l => l.TenantId == tenantId && 
                            !l.IsDeleted && 
                            l.CreatedAt >= startOfMonthUtc && 
                            l.CreatedAt < endOfMonthUtc)
                .SumAsync(l => (decimal?)l.PrincipalAmount.Amount, cancellationToken) ?? 0m;

            // 2. Préstamos Activos (Estado: Active)
            var activeLoansCount = await _context.Loans
                .CountAsync(l => l.TenantId == tenantId && 
                                 !l.IsDeleted && 
                                 l.Status == LoanStatus.Active, cancellationToken);

            // 3. Clientes Activos (Habilitados y no eliminados)
            var activeCustomersCount = await _context.Customers
                .CountAsync(c => c.TenantId == tenantId && 
                                 c.IsActive && 
                                 !c.IsDeleted, cancellationToken);

            // 4. Cobradores Activos (Habilitados y no eliminados)
            var activeCollectorsCount = await _context.Collectors
                .CountAsync(col => col.TenantId == tenantId && 
                                   col.IsActive && 
                                   !col.IsDeleted, cancellationToken);

            // 5. Actividad de hoy (Lista de cobros hechos el día de hoy)
            var todayPayments = await (
                from p in _context.Payments
                join col in _context.Collectors on p.CollectorId equals col.Id
                join u in _context.Users on col.UserId equals u.Id
                join l in _context.Loans on p.LoanId equals l.Id
                join cust in _context.Customers on l.CustomerId equals cust.Id
                where p.TenantId == tenantId && 
                      !p.IsDeleted && 
                      p.PaidAt >= startOfTodayUtc &&
                      p.PaidAt < endOfTodayUtc
                orderby p.PaidAt descending
                select new TodayPaymentActivity(
                    p.Id,
                    u.FullName,
                    cust.Name,
                    p.AmountPaid.Amount,
                    p.PaidAt
                )
            ).ToListAsync(cancellationToken);

            return new DashboardSummary(
                totalLentThisMonth,
                activeLoansCount,
                activeCustomersCount,
                activeCollectorsCount,
                todayPayments
            );
        }
    }
}
