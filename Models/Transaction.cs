using System;

namespace BankApp.Models
{
    public class Transaction
    {
        public string Type { get; }
        public int Amount { get; }
        public DateTime Date { get; }

        public Transaction(string type, int amount)
        {
            Type = type;
            Amount = amount;
            Date = DateTime.Now;
        }
    }
}
