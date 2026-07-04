using System;
using LendingSystem.Core.Modules.Shared.Domain.Entities;
using LendingSystem.Core.Modules.Shared.Domain.ValueObjects;

namespace LendingSystem.Core.Modules.Expenses.Domain.Entities
{
    public enum ExpenseStatus
    {
        Pending,
        Approved,
        Rejected
    }

    public class Expense : BaseEntity, ISoftDelete
    {
        public Guid TenantId { get; private set; }
        public Guid CollectorId { get; private set; }
        public DateTime ExpenseDate { get; private set; }
        public Guid ExpenseCategoryId { get; private set; }
        public Money Amount { get; private set; } = null!;
        public string? Description { get; private set; }
        public string? ReceiptPhotoUrl { get; private set; }
        public Location Location { get; private set; } = null!;
        public string? ExpenseAddress { get; private set; }
        public ExpenseStatus Status { get; private set; }
        public string? AdminComment { get; private set; }
        public Guid? ApprovedById { get; private set; }
        public DateTime? ApprovedAt { get; private set; }

        // ISoftDelete properties
        public bool IsDeleted { get; private set; }
        public DateTime? DeletedAt { get; private set; }

        protected Expense() { }

        public Expense(Guid tenantId, Guid collectorId, Guid expenseCategoryId, decimal amount, string? description, string? receiptPhotoUrl, Location location, string? expenseAddress)
        {
            if (tenantId == Guid.Empty)
                throw new ArgumentException("Tenant ID cannot be empty.", nameof(tenantId));
            if (amount <= 0)
                throw new ArgumentException("Amount must be greater than zero.", nameof(amount));

            TenantId = tenantId;
            CollectorId = collectorId;
            ExpenseDate = DateTime.UtcNow;
            ExpenseCategoryId = expenseCategoryId;
            Amount = amount;
            Description = description;
            ReceiptPhotoUrl = receiptPhotoUrl;
            Location = location ?? throw new ArgumentNullException(nameof(location));
            ExpenseAddress = expenseAddress;
            Status = ExpenseStatus.Pending;
        }

        public void Approve(Guid adminId, string? comment)
        {
            if (Status != ExpenseStatus.Pending)
                throw new InvalidOperationException("Only pending expenses can be approved.");

            Status = ExpenseStatus.Approved;
            ApprovedById = adminId;
            ApprovedAt = DateTime.UtcNow;
            AdminComment = comment;
            UpdateModifiedDate();
        }

        public void Reject(Guid adminId, string reason)
        {
            if (Status != ExpenseStatus.Pending)
                throw new InvalidOperationException("Only pending expenses can be rejected.");
            if (string.IsNullOrWhiteSpace(reason))
                throw new ArgumentException("Must provide a reason for rejecting the expense.", nameof(reason));

            Status = ExpenseStatus.Rejected;
            ApprovedById = adminId;
            ApprovedAt = DateTime.UtcNow;
            AdminComment = reason;
            UpdateModifiedDate();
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