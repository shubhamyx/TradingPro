using System;
using System.Collections.Generic;
using System.Text;
using TradingPro.Domain.Exceptions;

namespace TradingPro.Domain.Entities
{
    public class Wallet
    {
        public Guid Id { get; private set; }
        public Guid UserId { get; private set; }
        public decimal Balance { get; private set; }
        public string Currency { get; private set; } = "INR";

        private Wallet() { }

        public static Wallet Create(Guid userId, decimal openingBalance)
        {
            if(userId == Guid.Empty)
            {
                throw new Exceptions.DomainException("User Id cannot be empty");
            }
            if(openingBalance < 0)
            {
                throw new Exceptions.DomainException("Opening balance cannot be negative");
            }

            return new Wallet
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                Balance = openingBalance,
                Currency = "INR"
            };
        }

        public void Credit(decimal amount)
        {
            if (amount <= 0)
                throw new DomainException("Credit amount must be positive.");
            Balance += amount;
        }

        public void Debit(decimal amount)
        {
            if (amount <= 0)
                throw new DomainException("Debit amount must be positive.");
            if (amount > Balance)
                throw new DomainException("Insufficient funds.");
            Balance -= amount;
        }


    }

}
