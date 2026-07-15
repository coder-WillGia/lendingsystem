using System;
using LendingSystem.Core.Modules.Shared.Domain.Entities;

namespace LendingSystem.Core.Modules.Customers.Domain
{
    public class CustomerReservation : BaseEntity
    {
        public Guid TenantId { get; private set; }
        public Guid CustomerId { get; private set; }
        public Guid CollectorId { get; private set; }
        public DateTime ReservedAt { get; private set; }
        public DateTime ExpiresAt { get; private set; }
        public bool AllowRemotePayment { get; private set; }

        protected CustomerReservation() { }

        public CustomerReservation(Guid tenantId, Guid customerId, Guid collectorId, int durationInMinutes)
        {
            if (tenantId == Guid.Empty)
                throw new ArgumentException("Tenant ID cannot be empty.", nameof(tenantId));
            if (customerId == Guid.Empty)
                throw new ArgumentException("Customer ID cannot be empty.", nameof(customerId));
            if (collectorId == Guid.Empty)
                throw new ArgumentException("Collector ID cannot be empty.", nameof(collectorId));

            Id = Guid.NewGuid();
            TenantId = tenantId;
            CustomerId = customerId;
            CollectorId = collectorId;
            ReservedAt = DateTime.UtcNow;
            ExpiresAt = ReservedAt.AddMinutes(durationInMinutes);
            AllowRemotePayment = false;
        }

        public void Extend(int durationInMinutes)
        {
            ExpiresAt = DateTime.UtcNow.AddMinutes(durationInMinutes);
        }

        public void EnableRemotePayment()
        {
            AllowRemotePayment = true;
            Extend(15);
        }
    }
}
