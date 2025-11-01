// Activity: Even or Odd checker

// --- Start of actual C# code ---
Console.WriteLine("===== Even or Odd Checker =====");
Console.WriteLine("Enter a number:");
int input = Convert.ToInt32(Console.ReadLine());

if (input % 2 == 0)
{
    Console.WriteLine($"{input} is even.");
}
else
{
    Console.WriteLine($"{input} is odd.");
}