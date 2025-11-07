// Activity: Reverse a string and check if it's a palindrome

// --- Start of actual C# code ---
using System;

class Program
{
    static void Main()
    {
        Console.Write("Enter a word or phrase: ");
        string input = Console.ReadLine();

        // Normalize input: remove spaces and convert to lowercase
        string cleaned = input.Replace(" ", "").ToLower();

        // Reverse the string
        char[] chars = cleaned.ToCharArray();
        Array.Reverse(chars);
        string reversed = new string(chars);

        // Compare
        if (cleaned == reversed)
            Console.WriteLine($"\"{input}\" is a palindrome!");
        else
            Console.WriteLine($"\"{input}\" is NOT a palindrome.");
    }
}