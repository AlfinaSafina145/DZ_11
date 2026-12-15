namespace DZ_13_1
{
    public class Buildings
    {
        private Building[] buildings = new Building[10];
        private int count = 0;

        public void Add(Building building)
        {
            if (count >= 10)
            {
                Console.WriteLine("Ошибка: массив заполнен, больше 10 зданий добавить нельзя.");
                return;
            }
            buildings[count] = building;
            count++;
        }

        public Building this[int number]
        {
            get
            {
                foreach (Building b in buildings)
                {
                    if (b != null && b.BuildingNumber == number)
                    {
                        return b;
                    }
                }
                Console.WriteLine($"Ошибка: здания с номером {number} нет.");
                return null;
            }
        }
    }
}

