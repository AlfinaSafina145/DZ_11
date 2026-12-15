using System;
using DZ_11.Classes;
using DZ_11.Interfaces;
using DZ_11.Model;

namespace DZ_11
{
    internal class Program
    {
        static void Main(string[] args)
        {
            AccountFactory factory = new AccountFactory();

            string number1 = factory.CreateAccount(1000m, AccountType.Savings);
            string number2 = factory.CreateAccount(500m);

            IAccount acc1 = factory.GetAccount(number1);
            IAccount acc2 = factory.GetAccount(number2);

            acc1.Holder = "Иванов Иван";
            acc2.Holder = "Петрова Анна";

            acc1.PrintInfo();
            acc2.PrintInfo();

            Console.WriteLine("\n--- Совершаем операции ---");
            acc1.Deposit(500m);
            acc1.Withdraw(200m);
            acc1.Transfer(acc2, 300m);

            acc1.PrintInfo();
            acc2.PrintInfo();

            acc1.PrintHistory();


            // Упражнение 14.1: тестируем DumpToScreen
            Console.WriteLine("\n--- Тестируем DumpToScreen ---");
            ((BankAccount)acc1).DumpToScreen();
            

            acc1.PrintInfo();

            Console.WriteLine("\n--- Меняем держателя счета ---");
            acc1.Holder = "Иванов Иван Петрович";
            Console.WriteLine($"Новый держатель счета {acc1.AccountNumber}: {acc1.Holder}");
            acc1.PrintInfo();



            Console.WriteLine("\n--- Закрываем счет ---");
            factory.CloseAccount(number1);

            IAccount closed = factory.GetAccount(number1);
            if (closed == null)
            {
                Console.WriteLine("Счет закрыт, объекта больше нет в хранилище.");
            }

            Console.WriteLine("\n--- Проверка ==, !=, Equals, ToString ---");

            BankAccount b1 = (BankAccount)factory.GetAccount(number2);
            BankAccount b2 = b1;
            Console.WriteLine(b1);
            Console.WriteLine($"b1 == b2: {b1 == b2}");
            Console.WriteLine($"b1.Equals(b2): {b1.Equals(b2)}");

            string number3 = factory.CreateAccount(777m, AccountType.Savings);
            BankAccount b3 = (BankAccount)factory.GetAccount(number3);
            Console.WriteLine($"b1 == b3: {b1 == b3}");
            Console.WriteLine($"b1 != b3: {b1 != b3}");
            Console.WriteLine(b3);

            // Упр 13.2
            Console.WriteLine("\n--- Обращаемся к транзакциям через индексатор ---");
            BankAccount indexed = (BankAccount)acc1;
            indexed[0].PrintTransaction();
            indexed[2].PrintTransaction();
            Console.WriteLine(indexed[99]); // проверка выхода за границы

        }
    }
}

