using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Survey_Analyzer
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<int> age = new List<int> ();

            // Ask user to enter ages
            Console.WriteLine("Enter the ages: ");

            // Loop to enter atleast 20 ages
            for (int i = 0; i < 20; i++) 
            {
              Console.Write($"Age # {i + 1}: ");
              int ages = int.Parse(Console.ReadLine());
              age.Add(ages); // Add ages to List
            }

            Console.WriteLine("-------------------------------------------------");

            double average = age.Average();// To find the average age
            int minAge = age.Min(); // to find the minimum age
            int maxAge = age.Max(); // to find the max age

            Console.WriteLine($"Average age: {average}");
            Console.WriteLine($"Minimum age: {minAge}");
            Console.WriteLine($"Max age: {maxAge}");

            Console.WriteLine("-------------------------------------------------");

            // count how many ages falls in a condition
            int under18 = age.Count(a => a < 18);
            int f18t035 = age.Count(a => a >= 18 && a <= 35);
            int f36to60 = age.Count(a => a >= 36 && a <= 60);
            int above60 = age.Count(a => a > 60);

            Console.WriteLine($"Number of ages under 18: {under18}");
            Console.WriteLine($"Number of ages 18 - 35: {f18t035}");
            Console.WriteLine($"Number of ages 36 - 60: {f36to60}");
            Console.WriteLine($"Number of ages above 60: {above60}");


        }
    }
}
