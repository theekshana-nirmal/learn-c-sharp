// Activity: Find the prime numbers 1-100

// --- Start of actual C# code ---
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Prime numbers between 1 and 100:");
        
        for (int number = 2; number <= 100; number++)
        {
            bool isPrime = true;
            for (int i = 2; i <= Math.Sqrt(number); i++)
            {
                if (number % i == 0)
                {
                    isPrime = false;
                    break;
                }
            }
            if (isPrime)
            {
                Console.WriteLine(number);
            }
        }
    }
}