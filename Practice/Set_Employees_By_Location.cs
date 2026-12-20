using System;
using System.Collections.Generic;

namespace Practice_Set_Employees_By_Location
{
    public class Set_Employees_By_Location
    {
        public static void Main(string[] args)
        {
            Console.Write("Number of Employee: ");
            int n = int.Parse(Console.ReadLine());

            Dictionary<string, List<string>> employeesByCity =
                new Dictionary<string, List<string>>();

            for (int i = 0; i < n; i++)
            {
                Console.Write((i + 1) + "> Enter name: ");
                string name = Console.ReadLine();
                Console.Write("Enter city: ");
                string city = Console.ReadLine();

                if (!employeesByCity.ContainsKey(city))
                    employeesByCity[city] = new List<string>();

                employeesByCity[city].Add(name);
            }

            foreach (KeyValuePair<string, List<string>> entry in employeesByCity)
                Console.WriteLine(entry.Key + ": " + string.Join(",", entry.Value));
        }
    }
}
