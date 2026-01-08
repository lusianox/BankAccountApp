using System;
using System.Collections.Generic;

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

        private List<Transaction> _transactions = new List<Transaction>();

        public void Deposit(int amount)
        {
            if (amount <= 0)
                throw new ArgumentException("Deposit amount must be positive.");

            Balance += amount;
            _transactions.Add(new Transaction("Deposit", amount));
        }

        public void Withdraw(int amount)
        {
            if (amount <= 0)
                throw new ArgumentException("Withdraw amount must be positive.");

            if (amount > Balance)
                throw new InvalidOperationException("Insufficient funds.");

            Balance -= amount;
            _transactions.Add(new Transaction("Withdraw", amount));
        }
        public void ShowInfo()
        {
            Console.WriteLine($"Owner: {Owner} | Balance: ${Balance}");
        }

        public void ShowTransactions()
        {
            if (_transactions.Count == 0)
            {
                Console.WriteLine("No transactions yet.");
                return;            
            }

            foreach (var t in _transactions)
            {
                Console.WriteLine($"{t.Date} - {t.Type}: ${t.Amount}");
            }
        }
    }
}
