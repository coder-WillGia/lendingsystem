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
        public LendingSystem.Core.Modules.Customers.Domain.Customer Customer { get; private set; } = null!;
        public Guid? CreatedByCollectorId { get; private set; }
        public Guid CreatedByUserId { get; private set; }
        public Guid? LoanConfigId { get; private set; }
        public LoanConfiguration? LoanConfiguration { get; private set; }
        public Money PrincipalAmount { get; private set; } = null!;
        public decimal InterestRate { get; private set; } // e.g. 18.90 for 18.90%
        public int TermInDays { get; private set; }
        public Money TotalDue { get; private set; } = null!;
        public Money OutstandingBalance { get; private set; } = null!;
        public LoanStatus Status { get; private set; }
        public DateTime StartDate { get; private set; }
        public DateOnly DueDate { get; private set; }
        public DateOnly FirstPaymentDate { get; private set; }
        public DateOnly LastPaymentDate { get; private set; }
        public bool ExcludeSundays { get; private set; }
        public int TotalInstallments { get; private set; }

        // ISoftDelete properties
        public bool IsDeleted { get; private set; }
        public DateTime? DeletedAt { get; private set; }

        private readonly List<Installment> _installments = new();
        public virtual IReadOnlyCollection<Installment> Installments => _installments.AsReadOnly();

        private readonly List<Payment> _payments = new();
        public virtual IReadOnlyCollection<Payment> Payments => _payments.AsReadOnly();

        protected Loan() { }

        public Loan(
            Guid tenantId, 
            Guid customerId, 
            Guid? createdByCollectorId, 
            Guid createdByUserId,
            Guid? loanConfigId, 
            decimal principalAmount, 
            decimal interestRate, 
            int termInDays, 
            DateOnly firstPaymentDate, 
            DateOnly lastPaymentDate, 
            bool excludeSundays,
            DateTime? startDate = null)
        {
            if (tenantId == Guid.Empty)
                throw new ArgumentException("Tenant ID cannot be empty.", nameof(tenantId));
            if (createdByUserId == Guid.Empty)
                throw new ArgumentException("CreatedByUserId cannot be empty.", nameof(createdByUserId));
            if (principalAmount <= 0)
                throw new ArgumentException("Amount must be greater than zero.", nameof(principalAmount));
            if (interestRate < 0)
                throw new ArgumentException("Interest rate cannot be negative.", nameof(interestRate));
            if (termInDays <= 0)
                throw new ArgumentException("Term in days must be greater than zero.", nameof(termInDays));
            if (lastPaymentDate < firstPaymentDate)
                throw new ArgumentException("Last payment date must be greater than or equal to first payment date.", nameof(lastPaymentDate));

            TenantId = tenantId;
            CustomerId = customerId;
            CreatedByCollectorId = createdByCollectorId;
            CreatedByUserId = createdByUserId;
            LoanConfigId = loanConfigId;
            PrincipalAmount = principalAmount;
            InterestRate = interestRate / 100;
            TermInDays = termInDays;
            FirstPaymentDate = firstPaymentDate;
            LastPaymentDate = lastPaymentDate;
            ExcludeSundays = excludeSundays;
            StartDate = startDate ?? DateTime.UtcNow;

            decimal total = principalAmount * (1 + InterestRate);
            TotalDue = total;
            OutstandingBalance = total;
            Status = LoanStatus.Active;
        }

        public void GenerateSchedule(DateOnly firstPaymentDate, DateOnly lastPaymentDate, bool excludeSundays, string adjustmentPosition = "last")
        {
            _installments.Clear();

            // 1. Calcular la cantidad de días cobrables en el rango
            int totalInstallments = 0;
            DateOnly currentDate = firstPaymentDate;

            while (currentDate <= lastPaymentDate)
            {
                if (!excludeSundays || currentDate.DayOfWeek != DayOfWeek.Sunday)
                {
                    totalInstallments++;
                }
                currentDate = currentDate.AddDays(1);
            }

            if (totalInstallments == 0)
            {
                throw new InvalidOperationException("Debe existir al menos un día cobrable en el rango especificado.");
            }

            TotalInstallments = totalInstallments;

            // 2. Calcular monto base por cuota
            decimal installmentBaseAmount = Math.Floor(TotalDue.Amount / totalInstallments);
            decimal remainder = TotalDue.Amount - (installmentBaseAmount * totalInstallments);
            bool adjustFirst = string.Equals(adjustmentPosition, "first", StringComparison.OrdinalIgnoreCase);

            currentDate = firstPaymentDate;
            int installmentNumber = 1;
            while (currentDate <= lastPaymentDate)
            {
                if (!excludeSundays || currentDate.DayOfWeek != DayOfWeek.Sunday)
                {
                    decimal amount;
                    if (adjustFirst)
                        amount = (installmentNumber == 1) ? (installmentBaseAmount + remainder) : installmentBaseAmount;
                    else
                        amount = (installmentNumber == totalInstallments) ? (installmentBaseAmount + remainder) : installmentBaseAmount;

                    _installments.Add(new Installment(Id, TenantId, installmentNumber, currentDate, amount));
                    installmentNumber++;
                }
                currentDate = currentDate.AddDays(1);
            }

            DueDate = lastPaymentDate;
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
        }

        public void UndoDelete()
        {
            IsDeleted = false;
            DeletedAt = null;
        }
    }
}