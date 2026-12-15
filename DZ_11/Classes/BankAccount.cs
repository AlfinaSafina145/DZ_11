#define DEBUG_ACCOUNT
using DZ_11.Interfaces;
using DZ_11.Model;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Security.Principal;

namespace DZ_11.Classes
{
    internal class BankAccount : IAccount
    {
        private static int lastAccountNumber = 0;
        private static int GenerateAccountNumber()
        {
            lastAccountNumber++;
            return lastAccountNumber;
        }
        public string AccountNumber { get; }

        public decimal balance;
        public decimal Balance
        {
            get { return balance; }
            private set
            {
                if (value >= 0) balance = value;
                else Console.WriteLine("Ошибка: баланс не может быть отрицательным!");
            }
        }

        public AccountType Type { get; }


        public string Holder { get; set; }

        // Упр 13.2
        public BankTransaction this[int index]
        {
            get
            {
                BankTransaction[] transactions = transactionHistory.ToArray();
                if (index < 0 || index >= transactions.Length)
                {
                    Console.WriteLine($"Ошибка: транзакции с номером {index} не существует.");
                    return null;
                }
                return transactions[index];
            }
        }

        private Queue<BankTransaction> transactionHistory;

        internal BankAccount()
        {
            AccountNumber = GenerateAccountNumber().ToString();
            transactionHistory = new Queue<BankTransaction>();
            Holder = "Не указан";
        }

        internal BankAccount(decimal initialBalance)
        {
            AccountNumber = GenerateAccountNumber().ToString();
            transactionHistory = new Queue<BankTransaction>();
            Balance = initialBalance;
            Holder = "Не указан";
        }

        internal BankAccount(AccountType accType)
        {
            AccountNumber = GenerateAccountNumber().ToString();
            transactionHistory = new Queue<BankTransaction>();
            Type = accType;
            Holder = "Не указан";
        }

        internal BankAccount(decimal initialBalance, AccountType accType)
        {
            AccountNumber = GenerateAccountNumber().ToString();
            transactionHistory = new Queue<BankTransaction>();
            Balance = initialBalance;
            Type = accType;
            Holder = "Не указан";
        }

        public void Deposit(decimal amount)
        {
            if (amount > 0)
            {
                Balance += amount;
                transactionHistory.Enqueue(new BankTransaction(amount));
                Console.WriteLine($"Счет {AccountNumber} пополнен на {amount} руб.");
            }
            else
            {
                Console.WriteLine("Ошибка: сумма пополнения должна быть больше нуля.");
            }
        }

        public void Withdraw(decimal amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Ошибка: сумма снятия должна быть больше нуля.");
            }
            else if (amount > Balance)
            {
                Console.WriteLine("Ошибка: недостаточно средств на счете.");
            }
            else
            {
                Balance -= amount;
                transactionHistory.Enqueue(new BankTransaction(-amount));
                Console.WriteLine($"Со счета {AccountNumber} успешно снято {amount} руб.");
            }
        }

        public void Transfer(IAccount targetAccount, decimal amount)
        {
            Console.WriteLine($"\n--- Попытка перевода {amount} руб. со счета {this.AccountNumber} на счет {targetAccount.AccountNumber} ---");

            if (amount <= 0)
            {
                Console.WriteLine("Ошибка: сумма перевода должна быть больше нуля.");
                return;
            }

            if (amount > Balance)
            {
                Console.WriteLine("Ошибка: недостаточно средств для перевода.");
                return;
            }

            this.Withdraw(amount);
            targetAccount.Deposit(amount);
            Console.WriteLine($"Перевод {amount} руб. выполнен успешно.");
        }

        public void PrintInfo()
        {
            Console.WriteLine($"[Счет {AccountNumber}] Баланс: {Balance} руб. | Тип: {Type} | Держатель: {Holder}");
        }

        public void PrintHistory()
        {
            Console.WriteLine($"\n--- История транзакций по счету {AccountNumber} ---");

            if (transactionHistory.Count == 0)
            {
                Console.WriteLine("История пуста.");
            }

            foreach (var trans in transactionHistory)
            {
                trans.PrintTransaction();
            }
        }

        // Упражнение 14.1: условный метод вывода деталей счёта
        [Conditional("DEBUG_ACCOUNT")]
        public void DumpToScreen()
        {
            Console.WriteLine("=== Детали банковского счёта ===");
            Console.WriteLine($"Номер счёта: {AccountNumber}");
            Console.WriteLine($"Владелец: {Holder}");
            Console.WriteLine($"Баланс: {Balance}");
            Console.WriteLine($"Транзакций в истории: {transactionHistory.Count}");
        }


        public void Dispose()
        {
            GC.SuppressFinalize(this);
            string fileName = $"history_{AccountNumber}.txt";
            List<string> lines = new List<string>();
            lines.Add($"История операций по счету: {AccountNumber}");

            foreach (var trans in transactionHistory)
            {
                string operation;
                if (trans.Amount > 0)
                {
                    operation = "Пополнение";
                }
                else
                {
                    operation = "Снятие";
                }
                lines.Add($"{trans.TransactionDate} | {operation} | {Math.Abs(trans.Amount)} руб.");
            }

            File.WriteAllLines(fileName, lines);
            Console.WriteLine($"\n[Dispose] История по счету {AccountNumber} сохранена в файл {fileName}");
        }

        public static bool operator ==(BankAccount left, BankAccount right)
        {
            if (ReferenceEquals(left, right)) return true;
            if (left is null || right is null) return false;
            return left.AccountNumber == right.AccountNumber;
        }

        public static bool operator !=(BankAccount left, BankAccount right)
        {
            return !(left == right);
        }

        public override bool Equals(object obj)
        {
            if (obj is BankAccount other)
                return this == other;
            return false;
        }

        public override int GetHashCode()
        {
            return AccountNumber.GetHashCode();
        }

        public override string ToString()
        {
            return $"[Счет {AccountNumber}] Баланс: {Balance} руб. | Тип: {Type} | Держатель: {Holder}";
        }
    }
}