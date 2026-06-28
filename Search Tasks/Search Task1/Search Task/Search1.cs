using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        List<int> numbers = new List<int>();

        Console.Write("Enter the number of integers: ");
        int n = int.Parse(Console.ReadLine());

        try
        {
            for (int i = 0; i < n; i++)
            {
                Console.Write("Enter integer " + (i + 1) + ": ");
                int value = int.Parse(Console.ReadLine());

                for (int j = 0; j < numbers.Count; j++)
                {
                    if (numbers[j] == value)
                    {
                        throw new ArgumentException("Duplicate numbers are not allowed.");
                    }
                }

                numbers.Add(value);
            }

            Console.WriteLine("All numbers are unique.");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine(ex.Message);
        }
        catch (FormatException)
        {
            Console.WriteLine("Please enter valid integers only.");
        }
    }
}