using System;
using System.Collections.Generic;

namespace Practice_Occurance
{
    public class Occurance
    {
        public static void Main(string[] args)
        {
            string input = Console.ReadLine().Replace(" ", "");
            Dictionary<char, int> counts = new Dictionary<char, int>();

            foreach (char ch in input)
            {
                if (!counts.ContainsKey(ch))
                    counts[ch] = 0;
                counts[ch]++;
            }

            foreach (KeyValuePair<char, int> item in counts)
                Console.WriteLine(item.Key + ": " + item.Value);
        }
    }
}
