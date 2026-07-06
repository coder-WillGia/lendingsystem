using System;
using LendingSystem.Core.Modules.Loans.Domain.Enums;
using LendingSystem.Core.Modules.Shared.Domain.Entities;
using LendingSystem.Core.Modules.Shared.Domain.ValueObjects;

namespace LendingSystem.Core.Modules.Loans.Domain.Entities
{
    public class Installment : BaseEntity
    {
        public Guid TenantId { get; private set; }
        public Guid LoanId { get; private set; }
        public int InstallmentNumber { get; private set; }
        public DateOnly DueDate { get; private set; }
        public Money Amount { get; private set; } = null!;
        public Money AmountPaid { get; private set; } = null!;
        public DateTime? PaidAt { get; private set; }
        public InstallmentStatus Status { get; private set; }

        protected Installment() { }

        public Installment(Guid loanId, Guid tenantId, int installmentNumber, DateOnly dueDate, decimal amount)
        {
            LoanId = loanId;
            TenantId = tenantId;
            InstallmentNumber = installmentNumber;
            DueDate = dueDate;
            Amount = amount;
            AmountPaid = Money.Zero;
            Status = InstallmentStatus.Pending;
        }

        public void ApplyPayment(decimal amount, DateTime paidAt)
        {
            decimal totalPaid = AmountPaid.Amount + amount;
            if (totalPaid > Amount.Amount)
                throw new InvalidOperationException("Accumulated paid amount cannot exceed installment amount.");

            AmountPaid = totalPaid;

            if (AmountPaid.Amount == Amount.Amount)
            {
                Status = InstallmentStatus.Paid;
                PaidAt = paidAt;
            }
        }

        public void CheckIfOverdue()
        {
            if (Status == InstallmentStatus.Pending && DateOnly.FromDateTime(DateTime.UtcNow) > DueDate)
            {
                Status = InstallmentStatus.Overdue;
            }
        }
    }
}