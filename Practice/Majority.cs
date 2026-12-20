using System;
using System.Collections.Generic;

namespace Practice_Majority
{
    public class Majority
    {
        public static void Main(string[] args)
        {
            int n = int.Parse(Console.ReadLine());
            int[] values = new int[n];

            for (int i = 0; i < n; i++)
                values[i] = int.Parse(Console.ReadLine());

            HashSet<int> checkedValues = new HashSet<int>();
            bool found = false;

            for (int i = 0; i < n; i++)
            {
                if (!checkedValues.Add(values[i]))
                    continue;

                int count = 0;
                for (int j = 0; j < n; j++)
                    if (values[j] == values[i])
                        count++;

                if (count > n / 2)
                {
                    Console.WriteLine("The element : " + values[i]);
                    found = true;
                }
            }

            if (!found)
                Console.WriteLine("There are no elements");
        }
    }
}
