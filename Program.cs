using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Survey_Age_Validator
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] ages = new int[5];
            int teenagerCount = 0;

            for (int i = 0; i < ages.Length; i++)
            {
                while (true)
                {
                    Console.Write($"Enter age for customer {i + 1} (between 10 and 99): ");
                    string input = Console.ReadLine();

                    if (int.TryParse(input, out int age) && age >= 10 && age <= 99)
                    {
                        ages[i] = age; 
                        if (age >= 13 && age <= 19)
                        {
                            teenagerCount++;
                        }
                        break; 
                    }
                    else
                    {
                        Console.WriteLine("Invalid age. Please enter a value between 10 and 99.");
                    }
                }
            }
            Console.WriteLine("\nList of valid ages:");
            foreach (int age in ages)
            {
                Console.WriteLine(age);
            }
            Console.WriteLine($"Number of teenagers (ages 13-19): {teenagerCount}");
        }
    }
}
