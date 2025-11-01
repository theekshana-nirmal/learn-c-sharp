// Activity: Sum of two numbers

// --- Start of actual C# code ---
Console.WriteLine("Enter first number:");
int num1 = int.Parse(Console.ReadLine()!);

Console.WriteLine("Enter second number:");
int num2 = int.Parse(Console.ReadLine()!);

int sum = num1 + num2;
Console.WriteLine($"The sum of {num1} and {num2} is {sum}.");