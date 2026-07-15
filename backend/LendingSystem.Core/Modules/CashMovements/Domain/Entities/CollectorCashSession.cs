using System;
using LendingSystem.Core.Modules.Shared.Domain.Entities;

namespace LendingSystem.Core.Modules.CashMovements.Domain.Entities
{
    public enum CashSessionStatus
    {
        Open,
        Closed
    }

    public class CollectorCashSession : BaseEntity
    {
        public Guid TenantId { get; private set; }
        public Guid CollectorId { get; private set; }
        public DateTime OpenedAt { get; private set; }
        public DateTime? ClosedAt { get; private set; }
        public CashSessionStatus Status { get; private set; }
        public decimal StartingCash { get; private set; }
        public decimal? DeclaredCash { get; private set; }
        public decimal? Difference { get; private set; }
        public string? Notes { get; private set; }

        protected CollectorCashSession() { }

        public CollectorCashSession(Guid tenantId, Guid collectorId, decimal startingCash)
        {
            if (tenantId == Guid.Empty)
                throw new ArgumentException("Tenant ID cannot be empty.", nameof(tenantId));
            if (collectorId == Guid.Empty)
                throw new ArgumentException("Collector ID cannot be empty.", nameof(collectorId));
            if (startingCash < 0)
                throw new ArgumentException("Starting cash cannot be negative.", nameof(startingCash));

            TenantId = tenantId;
            CollectorId = collectorId;
            OpenedAt = DateTime.UtcNow;
            Status = CashSessionStatus.Open;
            StartingCash = startingCash;
        }

        public void Close(decimal declaredCash, decimal expectedCash, string? notes)
        {
            if (Status == CashSessionStatus.Closed)
                throw new InvalidOperationException("Session is already closed.");

            ClosedAt = DateTime.UtcNow;
            Status = CashSessionStatus.Closed;
            DeclaredCash = declaredCash;
            Difference = declaredCash - expectedCash;
            Notes = notes;
            UpdateModifiedDate();
        }
    }
}
