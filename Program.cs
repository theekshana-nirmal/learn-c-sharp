// Activity: Area of a circle calculation

// --- Start of actual C# code ---
Console.WriteLine("===== Area of a Circle Calculation =====");
Console.WriteLine("Enter the radius of the circle:");
int radius = Convert.ToInt32(Console.ReadLine());
double area = Math.PI * Math.Pow(radius, 2);

Console.WriteLine($"The area of the circle with radius {radius} is: {area}");
