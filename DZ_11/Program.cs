using System;

namespace DZ_13_1
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Создаем первое здание:");
            Building house1 = new Building(height: 30.0, floors: 10, apartmentsTotal: 120, entrances: 2);
            house1.PrintInfo();

            Console.WriteLine("\nСоздаем второе здание:");
            Building house2 = new Building(15.5, 5, 40, 1);
            house2.PrintInfo();

            // Тестовый пример: запись и чтение через свойства
            Console.WriteLine("\n--- Меняем данные здания через свойства ---");
            house1.Floors = 12;
            Console.WriteLine($"Новая этажность дома 1: {house1.Floors}");
            house1.Entrances = 3;
            house1.PrintInfo();

            // Тестовый пример: проверка в set
            Console.WriteLine("\n--- Пробуем записать неверные значения ---");
            house1.Height = -5;
            Console.WriteLine($"Высота осталась прежней: {house1.Height}");
            house1.ApartmentsTotal = -10;
        }
    }
}


