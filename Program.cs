// Activity: simple example demonstrating the use of global variables in C#.

// --- Start of actual C# code ---
using System;
using System.Threading;

static class Globals
{
    // Mutable global (be careful!)
    public static int Counter = 0;

    // Prefer properties to control writes
    private static string _mode = "dev";
    public static string Mode
    {
        get => _mode;
        set => _mode = value ?? "dev";
    }

    // Compile-time constant vs runtime readonly
    public const string AppName = "MyApp";          // const: must be known at compile time
    public static readonly DateTime StartAt = DateTime.UtcNow; // set once at startup
}

class Worker
{
    public void DoWork()
    {
        // Thread-safe increment for a global int
        int newValue = Interlocked.Increment(ref Globals.Counter);
        Console.WriteLine($"[{Globals.Mode}] {Globals.AppName} count = {newValue}");
    }
}

class Program
{
    static void Main()
    {
        Globals.Mode = "prod";
        new Worker().DoWork();
        new Worker().DoWork();
    }
}