// Activity: Make a simple Calculator

// --- Start of actual C# code ---
using System;

class Calculator
{
    static void Main(string[] args)
    {
        while (true)
        {
            Console.WriteLine("=== Simple Calculator ===");
            Console.WriteLine(
                "1 - Addition\n" +
                "2 - Subtraction\n" +
                "3 - Multiplication\n" +
                "4 - Division\n" +
                "5 - Exit"
                );
            
            Console.WriteLine();

            Console.Write("Select an operation (1-5): ");
            string choice = Console.ReadLine();

            if (choice == "5")
            {
                Console.WriteLine("Exiting the calculator!");
                break;
            }
            else if (choice is not ("1" or "2" or "3" or "4"))
            {
                Console.WriteLine("Invalid choice. Please select a valid operation.");
                continue;
            }
            else
            {
                Console.Write("Enter first number: ");
                double num1 = Convert.ToDouble(Console.ReadLine());
                Console.Write("Enter second number: ");
                double num2 = Convert.ToDouble(Console.ReadLine());
                
                double result;

                switch (choice)
                {
                    case "1":
                        result = num1 + num2;
                        Console.WriteLine("Answer: " + result.ToString("F2"));
                        break;
                    case "2":
                        result = num1 - num2;
                        Console.WriteLine("Answer: " + result.ToString("F2"));
                        break;
                    case "3":
                        result = num1 * num2;
                        Console.WriteLine("Answer: " + result.ToString("F2"));
                        break;
                    case "4":
                        if (num2 != 0)
                        {
                            result = num1 / num2;
                            Console.WriteLine("Answer: " + result.ToString("F2"));
                        }
                        else
                        {
                            Console.WriteLine("Error: Division by zero!");
                        }
                        break;
                    default:
                        Console.WriteLine("Error!");
                        break;
                }
            }
            Console.WriteLine();
        }
    }
}