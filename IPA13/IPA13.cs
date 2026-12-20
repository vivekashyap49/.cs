using System;

namespace IPA13
{
    public class Solution
    {
        public static void Main(string[] args)
        {
            AutonomousCar[] cars = new AutonomousCar[4];
            for (int i = 0; i < cars.Length; i++)
            {
                int id = int.Parse(Console.ReadLine());
                string brand = Console.ReadLine();
                int conducted = int.Parse(Console.ReadLine());
                int passed = int.Parse(Console.ReadLine());
                string environment = Console.ReadLine();
                cars[i] = new AutonomousCar(id, brand, conducted, passed, environment);
            }

            string environmentInput = Console.ReadLine();
            string brandInput = Console.ReadLine();

            int totalPassed = findTestPassedByEnv(cars, environmentInput);
            Console.WriteLine(totalPassed > 0 ? totalPassed.ToString() :
                "There are no tests passed in this particular environment");

            AutonomousCar result = updateCarGrade(cars, brandInput);
            if (result != null)
                Console.WriteLine(result.Brand + "::" + result.Grade);
            else
                Console.WriteLine("No Car is available with the specified brand");
        }

        public static int findTestPassedByEnv(AutonomousCar[] cars, string environment)
        {
            int sum = 0;
            foreach (AutonomousCar car in cars)
            {
                if (string.Equals(car.Environment, environment, StringComparison.OrdinalIgnoreCase))
                    sum += car.NoOfTestsPassed;
            }
            return sum;
        }

        public static AutonomousCar updateCarGrade(AutonomousCar[] cars, string brand)
        {
            foreach (AutonomousCar car in cars)
            {
                if (string.Equals(car.Brand, brand, StringComparison.OrdinalIgnoreCase))
                {
                    double rating = (double)car.NoOfTestsPassed * 100 / car.NoOfTestsConducted;
                    car.Grade = rating >= 80 ? "A1" : "B2";
                    return car;
                }
            }
            return null;
        }
    }

    public class AutonomousCar
    {
        private int carId;
        private string brand;
        private int noOfTestsConducted;
        private int noOfTestsPassed;
        private string environment;
        private string grade;

        public AutonomousCar(int carId, string brand, int noOfTestsConducted,
            int noOfTestsPassed, string environment)
        {
            this.carId = carId;
            this.brand = brand;
            this.noOfTestsConducted = noOfTestsConducted;
            this.noOfTestsPassed = noOfTestsPassed;
            this.environment = environment;
            this.grade = "";
        }

        public int CarId { get { return carId; } set { carId = value; } }
        public string Brand { get { return brand; } set { brand = value; } }
        public int NoOfTestsConducted { get { return noOfTestsConducted; } set { noOfTestsConducted = value; } }
        public int NoOfTestsPassed { get { return noOfTestsPassed; } set { noOfTestsPassed = value; } }
        public string Environment { get { return environment; } set { environment = value; } }
        public string Grade { get { return grade; } set { grade = value; } }
    }
}
