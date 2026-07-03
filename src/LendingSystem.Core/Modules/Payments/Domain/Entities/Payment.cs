using System;
using LendingSystem.Core.Modules.Shared.Domain.Entities;
using LendingSystem.Core.Modules.Shared.Domain.ValueObjects;

namespace LendingSystem.Core.Modules.Payments.Domain.Entities
{
    public class Payment : BaseEntity
    {
        public Guid LoanId { get; private set; }
        public Guid CollectorId { get; private set; }
        public Money AmountPaid { get; private set; } = null!;
        public DateTime PaidAt { get; private set; }
        public Location Location { get; private set; } = null!;
        public string? CollectionAddress { get; private set; }
        public string? Notes { get; private set; }

        protected Payment() { }

        public Payment(Guid loanId, Guid collectorId, decimal amountPaid, Location location, string? collectionAddress, string? notes)
        {
            if (amountPaid <= 0)
                throw new ArgumentException("Payment amount must be positive.", nameof(amountPaid));

            Id = Guid.NewGuid();
            LoanId = loanId;
            CollectorId = collectorId;
            AmountPaid = amountPaid;
            PaidAt = DateTime.UtcNow;
            Location = location ?? throw new ArgumentNullException(nameof(location));
            CollectionAddress = collectionAddress;
            Notes = notes;
        }
    }
}