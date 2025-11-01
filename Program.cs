// Activity: Grade Evaluator

// --- Start of actual C# code ---
Console.WriteLine("===== Grade Evaluator =====");
Console.Write("Enter your score (0-100): ");
int score = Convert.ToInt32(Console.ReadLine());

if (score < 0 || score > 100)
{
    Console.WriteLine("Invalid score. Please enter a score between 0 and 100.");
}
else if (score >= 90)
{
    Console.WriteLine("Your grade is: A");
}
else if (score >= 80)
{
    Console.WriteLine("Your grade is: B");
}
else if (score >= 70)
{
    Console.WriteLine("Your grade is: C");
}
else if (score >= 60)
{
    Console.WriteLine("Your grade is: D");
}
else
{
    Console.WriteLine("Your grade is: F");
}
