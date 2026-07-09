using System;

namespace LendingSystem.Core.Modules.Loans.Domain.Entities
{
    public class LoanConfiguration
    {
        public Guid Id { get; private set; }
        public int TermInDays { get; private set; }
        public decimal InterestRate { get; private set; }
        public bool IsActive { get; private set; }
        public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; private set; }

        protected LoanConfiguration() { }

        public LoanConfiguration(Guid id, int termInDays, decimal interestRate, bool isActive)
        {
            Id = id;
            TermInDays = termInDays;
            InterestRate = interestRate;
            IsActive = isActive;
        }

        public void Update(int termInDays, decimal interestRate, bool isActive)
        {
            TermInDays = termInDays;
            InterestRate = interestRate;
            IsActive = isActive;
            UpdatedAt = DateTime.UtcNow;
        }
    }
}
