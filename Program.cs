// Activity: Greeting the user

// --- Start of actual C# code ---
Console.WriteLine("Enter your name:");
string name = Console.ReadLine() ?? "Guest";
Console.WriteLine($"Hello, {name}!");