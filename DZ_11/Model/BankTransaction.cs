using System;
using System.Collections.Generic;
using System.Text;

namespace DZ_11.Model
{
    internal class BankTransaction
    {
        public DateTime TransactionDate { get; }
        public decimal Amount { get; }

        public BankTransaction(decimal amount)
        {
            TransactionDate = DateTime.Now;
            Amount = amount;
        }

        public void PrintTransaction()
        {
            string operation;
            if (Amount > 0)
            {
                operation = "Пополнение";
            }
            else
            {
                operation = "Снятие";
            }
            decimal absoluteAmount = Math.Abs(Amount);
            Console.WriteLine($"{TransactionDate} | {operation} | {absoluteAmount} руб.");
        }
    }
}