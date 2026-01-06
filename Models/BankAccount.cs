using System;

namespace BankApp.Models
{
    public class BankAccount
    {
        public string Owner { get; private set; }
        public int Balance { get; private set; }

        public BankAccount(string owner, int initialBalance)
        {
            if (string.IsNullOrWhiteSpace(owner))
                throw new ArgumentException("Owner name cannot be empty.");

            if (initialBalance < 0)
                throw new ArgumentException("Initial balance cannot be negative.");

            Owner = owner;
            Balance = initialBalance;
        }

        public void Deposit(int amount)
        {
            if (amount <= 0)
                throw new ArgumentException("Deposit amount must be positive.");

            Balance += amount;
        }

        public void Withdraw(int amount)
        {
            if (amount <= 0)
                throw new ArgumentException("Withdraw amount must be positive.");

            if (amount > Balance)
                throw new InvalidOperationException("Insufficient funds.");

            Balance -= amount;
        }
        public void ShowInfo()
        {
            Console.WriteLine($"Owner: {Owner} | Balance: ${Balance}");
        }
    }
}
