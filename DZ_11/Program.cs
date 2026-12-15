using DZ_11.Classes;
using System;
using System.Security.Principal;

namespace DZ_11
{
    internal class Program
    {
        static void Main(string[] args)
        {
                  Console.WriteLine("\n--- Упражнение 12.2: рациональные числа ---");

            Rational r1 = new Rational(1, 2);
            Rational r2 = new Rational(2, 4); // сократится в 1/2

            Console.WriteLine($"r1 = {r1}, r2 = {r2}");
            Console.WriteLine($"r1 == r2: {r1 == r2}");          // True
            Console.WriteLine($"r1.Equals(r2): {r1.Equals(r2)}"); // True
            Console.WriteLine($"r1 > r2: {r1 > r2}");             // False

            Rational r3 = new Rational(3, 4);
            Console.WriteLine($"\n{r1} + {r3} = {r1 + r3}"); // 5/4
            Console.WriteLine($"{r1} - {r3} = {r1 - r3}");   // -1/4
            Console.WriteLine($"{r1} * {r3} = {r1 * r3}");   // 3/8
            Console.WriteLine($"{r1} / {r3} = {r1 / r3}");   // 2/3
            Console.WriteLine($"{r1} % {r3} = {r1 % r3}");   // остаток

            Console.WriteLine($"\n{r1}++ = {r1++}");         // было 1/2, вернуло 1/2
            Console.WriteLine($"теперь r1 = {r1}");          // стало 3/2
            Console.WriteLine($"--({r1}) = {--r1}");         // снова 1/2

            Console.WriteLine($"\nдробь -> float: {(float)r3}"); // 0.75
            Rational r4 = 5;                                      // int -> дробь
            Console.WriteLine($"int -> дробь: {r4}");             // 5/1
            int whole = (int)new Rational(7, 2);                  // дробь -> int
            Console.WriteLine($"дробь 7/2 -> int: {whole}");


            // Упр 14.2
            Console.WriteLine("\n--- Информация о разработчике класса Rational ---");

            object[] attrs = typeof(Rational).GetCustomAttributes(typeof(DeveloperInfoAttribute), false);

            foreach (DeveloperInfoAttribute attr in attrs)
            {
                Console.WriteLine($"Разработчик: {attr.Developer}");
                Console.WriteLine($"Дата разработки: {attr.Date}");
            }

        }
    }
}
