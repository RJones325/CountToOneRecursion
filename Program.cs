// Name: Ray Jones
// Course: CST-250
// Instructor: Gary Ratterree
// Assignment: Activity 3 – Recursion
// Date: 4/19/26

using System;

namespace CountToOneRecursion
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter a positive number: ");
            string input = Console.ReadLine()?? "";

            if (int.TryParse(input, out int number) && number > 0)
            {
                int result = Utility.CountToOne(number);
                Console.WriteLine($"\nFinished. Final result: {result}");
            }
            else
            {
                Console.WriteLine("Invalid input.");
            }

            Console.WriteLine("\nPress any key to exit.");
            Console.ReadKey();
        }
    }
    internal static class Utility
    {
        /// <summary>
        /// Recursively reduces a number to one.
        /// </summary>
        internal static int CountToOne(int number)
        {
            Console.WriteLine(number);

            // Base case
            if (number == 1)
            {
                return 1;
            }

            // Recursive logic
            if (number % 2 == 0)
            {
                return CountToOne(number / 2);
            }
            else
            {
                return CountToOne(number + 1);
            }
        }
    }
}