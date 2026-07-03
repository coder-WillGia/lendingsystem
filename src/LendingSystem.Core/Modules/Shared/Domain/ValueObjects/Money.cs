using System;

namespace LendingSystem.Core.Modules.Shared.Domain.ValueObjects
{
    public class Money
    {
        public decimal Amount { get; }

        public Money(decimal amount)
        {
            if (amount < 0)
                throw new ArgumentException("Money amount cannot be negative.", nameof(amount));

            Amount = amount;
        }

        public static Money Zero => new Money(0);

        public static implicit operator decimal(Money money) => money.Amount;
        public static implicit operator Money(decimal amount) => new Money(amount);

        public static Money operator +(Money a, Money b) => new Money(a.Amount + b.Amount);
        public static Money operator -(Money a, Money b) => new Money(a.Amount - b.Amount);

        public override bool Equals(object? obj)
        {
            if (obj is Money other)
                return Amount == other.Amount;
            return false;
        }

        public override int GetHashCode() => Amount.GetHashCode();

        public override string ToString() => $"";
    }
}