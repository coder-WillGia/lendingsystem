using System;
using System.Collections.Generic;
using System.Linq;
using LendingSystem.Core.Modules.Loans.Domain.Enums;
using LendingSystem.Core.Modules.Shared.Domain.Entities;
using LendingSystem.Core.Modules.Shared.Domain.ValueObjects;
using LendingSystem.Core.Modules.Payments.Domain.Entities;

namespace LendingSystem.Core.Modules.Loans.Domain.Entities
{
    public class Loan : BaseEntity, ISoftDelete
    {
        public Guid TenantId { get; private set; }
        public Guid CustomerId { get; private set; }
        public LendingSystem.Core.Modules.Clients.Domain.Entities.Customer Customer { get; private set; } = null!;
        public Guid CreatedByCollectorId { get; private set; }
        public Money PrincipalAmount { get; private set; } = null!;
        public decimal InterestRate { get; private set; } // e.g. 0.20 for 20%
        public int TermInDays { get; private set; }
        public Money TotalDue { get; private set; } = null!;
        public Money OutstandingBalance { get; private set; } = null!;
        public LoanStatus Status { get; private set; }
        public DateTime StartDate { get; private set; }
        public DateTime DueDate { get; private set; }

        // ISoftDelete properties
        public bool IsDeleted { get; private set; }
        public DateTime? DeletedAt { get; private set; }

        private readonly List<Installment> _installments = new();
        public virtual IReadOnlyCollection<Installment> Installments => _installments.AsReadOnly();

        private readonly List<Payment> _payments = new();
        public virtual IReadOnlyCollection<Payment> Payments => _payments.AsReadOnly();

        protected Loan() { }

        public Loan(Guid tenantId, Guid customerId, Guid createdByCollectorId, decimal principalAmount, decimal interestRate, int termInDays, DateTime startDate)
        {
            if (tenantId == Guid.Empty)
                throw new ArgumentException("Tenant ID cannot be empty.", nameof(tenantId));
            if (principalAmount <= 0)
                throw new ArgumentException("Amount must be greater than zero.", nameof(principalAmount));
            if (interestRate < 0)
                throw new ArgumentException("Interest rate cannot be negative.", nameof(interestRate));
            if (termInDays <= 0)
                throw new ArgumentException("Term in days must be greater than zero.", nameof(termInDays));

            TenantId = tenantId;
            CustomerId = customerId;
            CreatedByCollectorId = createdByCollectorId;
            PrincipalAmount = principalAmount;
            InterestRate = interestRate;
            TermInDays = termInDays;
            StartDate = startDate;

            decimal total = principalAmount * (1 + interestRate);
            TotalDue = total;
            OutstandingBalance = total;
            Status = LoanStatus.Active;
        }

        public void GenerateSchedule(DateTime firstPaymentDate, bool skipSundays = true)
        {
            _installments.Clear();
            decimal installmentBaseAmount = Math.Round(TotalDue.Amount / TermInDays, 2);
            decimal totalGenerated = 0;

            DateTime currentDate = firstPaymentDate.Date;

            for (int i = 1; i <= TermInDays; i++)
            {
                if (skipSundays)
                {
                    while (currentDate.DayOfWeek == DayOfWeek.Sunday)
                    {
                        currentDate = currentDate.AddDays(1);
                    }
                }

                decimal amount = (i == TermInDays) 
                    ? (TotalDue.Amount - totalGenerated) 
                    : installmentBaseAmount;

                _installments.Add(new Installment(Id, TenantId, i, currentDate, amount));
                totalGenerated += amount;
                currentDate = currentDate.AddDays(1);
            }

            DueDate = _installments.Last().DueDate;
        }

        public void RegisterPayment(decimal amountPaid, DateTime paidAt)
        {
            if (amountPaid <= 0)
                throw new ArgumentException("Payment amount must be greater than zero.");
            if (amountPaid > OutstandingBalance.Amount)
                throw new InvalidOperationException("Payment exceeds the loan's outstanding balance.");

            OutstandingBalance = OutstandingBalance.Amount - amountPaid;

            decimal remaining = amountPaid;
            foreach (var installment in _installments.Where(i => i.Status != InstallmentStatus.Paid).OrderBy(i => i.InstallmentNumber))
            {
                if (remaining <= 0) break;

                decimal unpaidInstallmentAmount = installment.Amount.Amount - installment.AmountPaid.Amount;
                if (remaining >= unpaidInstallmentAmount)
                {
                    installment.ApplyPayment(unpaidInstallmentAmount, paidAt);
                    remaining -= unpaidInstallmentAmount;
                }
                else
                {
                    installment.ApplyPayment(remaining, paidAt);
                    remaining = 0;
                }
            }

            if (OutstandingBalance.Amount == 0)
            {
                Status = LoanStatus.Paid;
            }
            UpdateModifiedDate();
        }

        public void Refinance()
        {
            if (Status != LoanStatus.Active && Status != LoanStatus.Overdue)
                throw new InvalidOperationException("Only active or overdue loans can be refinanced.");

            Status = LoanStatus.Refinanced;
            UpdateModifiedDate();
        }

        public void MarkAsOverdue()
        {
            if (Status == LoanStatus.Active)
            {
                Status = LoanStatus.Overdue;
                UpdateModifiedDate();
            }
        }

        public void Delete()
        {
            IsDeleted = true;
            DeletedAt = DateTime.UtcNow;
            foreach (var installment in _installments)
            {
                // Note: Cascaded deletion conceptually applies logically
            }
        }

        public void UndoDelete()
        {
            IsDeleted = false;
            DeletedAt = null;
        }
    }
}