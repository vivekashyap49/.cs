using System;

namespace Practice_FootwearSecondHighest
{
    public class Test
    {
        public static void Main(string[] args)
        {
            Footwear[] footwear = new Footwear[5];

            for (int i = 0; i < footwear.Length; i++)
            {
                int id = int.Parse(Console.ReadLine());
                string name = Console.ReadLine();
                string type = Console.ReadLine();
                int price = int.Parse(Console.ReadLine());
                footwear[i] = new Footwear(id, name, type, price);
            }

            string typeInput = Console.ReadLine();
            string brandInput = Console.ReadLine();

            int count = GetCountByType(footwear, typeInput);
            Console.WriteLine(count > 0 ? count.ToString() : "Footwear not available");

            Footwear second = GetSecondHighestPriceByBrand(footwear, brandInput);
            if (second != null)
                Console.WriteLine(second.Price);
            else
                Console.WriteLine("Brand not available");
        }

        public static int GetCountByType(Footwear[] footwear, string type)
        {
            int count = 0;
            foreach (Footwear item in footwear)
            {
                if (string.Equals(item.Type, type, StringComparison.OrdinalIgnoreCase))
                    count++;
            }
            return count;
        }

        public static Footwear GetSecondHighestPriceByBrand(Footwear[] footwear, string brand)
        {
            Footwear[] matching = Array.FindAll(footwear,
                item => string.Equals(item.Name, brand, StringComparison.OrdinalIgnoreCase));

            Array.Sort(matching, (a, b) => b.Price.CompareTo(a.Price));
            return matching.Length >= 2 ? matching[1] : null;
        }
    }

    public class Footwear
    {
        private int id;
        private string name;
        private string type;
        private int price;

        public Footwear(int id, string name, string type, int price)
        {
            this.id = id;
            this.name = name;
            this.type = type;
            this.price = price;
        }

        public int Id { get { return id; } set { id = value; } }
        public string Name { get { return name; } set { name = value; } }
        public string Type { get { return type; } set { type = value; } }
        public int Price { get { return price; } set { price = value; } }
    }
}
