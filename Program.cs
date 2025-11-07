// Activity: Write a program to check if a number is even or odd. and Display all even numbers 1-10 using loop.

// --- Start of actual C# code ---
using System;

class Program
{
    static void Main(String[] args)
    {
        // Check if a single number is even or odd
        Console.Write("Enter a number: ");
        int number = Convert.ToInt32(Console.ReadLine());
        if (number % 2 == 0)
        {
            Console.WriteLine($"{number} is even.");
        }
        else
        {
            Console.WriteLine($"{number} is odd.");
        }

        // Check if numbers from 1 to 10 are even or odd
        Console.WriteLine("=== Using for loop ===");
        for (int i = 1; i <= 10; i++)
        {
            if (i % 2 == 0)
            {
                Console.WriteLine($"{i} is even");
            }
            else
            {
                Console.WriteLine($"{i} is odd");
            }
        }

        Console.WriteLine();
        Console.WriteLine("=== Using Do while loop ===");
        //in do while loop way
        number = 1;
        do
        {
            if (number % 2 == 0)
            {
                Console.WriteLine($"{number} is even.");
            }
            else
            {
                Console.WriteLine($"{number} is odd.");
            }
            number++;
        } while (number <= 10);
    }
}