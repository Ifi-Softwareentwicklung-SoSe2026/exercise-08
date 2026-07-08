using System;
using System.Threading;

namespace ProcessSimulator;

internal class Program
{
    private static void Main()
    {
        Console.CursorVisible = false;
        Console.WriteLine("=== Process Simulator ===");
        Console.WriteLine();

        string[] steps =
        {
            "Downloading data 1",
            "Validating input 1",
            "Downloading data 2",
            "Validating input 2",
            "Processing records",
            "Generating report",
            "Publishing results 1",
            "Publishing results 2",
            "Cleaning up"
        };

        // This implementation is intentionally linear and tightly coupled.
        // The process logic, UI, warnings, and final output are all mixed together.
        foreach (string step in steps)
        {
            Console.WriteLine($"Starting: {step}");

            for (int percent = 0; percent <= 100; percent += 5)
            {
                DrawProgressBar(step, percent);

                if (percent == 50)
                {
                    Console.WriteLine($"  Warning: {step} is only halfway done.");
                }

                Thread.Sleep(80);
            }

            Console.WriteLine($"Completed: {step}");
            Console.WriteLine();
        }

        Console.WriteLine("All process steps completed.");
        Console.CursorVisible = true;
    }

    private static void DrawProgressBar(string stepName, int percent)
    {
        const int width = 30;
        int filled = percent * width / 100;

        string bar = new string('#', filled) + new string('-', width - filled);
        Console.Write($"\r{stepName,-22} [{bar}] {percent,3}%");

        if (percent == 100)
        {
            Console.WriteLine();
        }
    }
}
