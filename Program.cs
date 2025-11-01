// Activity: Temperature Converter Application

// --- Start of actual C# code ---
Console.WriteLine("===== Temperature Converter =====");
Console.Write("1 - Celsius to Fahrenheit" +
    "\n2 - Fahrenheit to Celsius" +
    "\nChoose an option (1 or 2): ");

int choice = Convert.ToInt32(Console.ReadLine());

if (choice == 1)
{
    Console.Write("Enter temperature in Celsius: ");
    double celsius = Convert.ToDouble(Console.ReadLine());
    double fahrenheit = (celsius * 9 / 5) + 32;
    Console.WriteLine($"{celsius}°C is {fahrenheit}°F");
}
else if (choice == 2)
{
    Console.Write("Enter temperature in Fahrenheit: ");
    double fahrenheit = Convert.ToDouble(Console.ReadLine());
    double celsius = (fahrenheit - 32) * 5 / 9;
    Console.WriteLine($"{fahrenheit}°F is {celsius}°C");
}
else
{
    Console.WriteLine("Invalid option selected.");
}