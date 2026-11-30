using System;
using FizzBuzz.Core;

namespace FizzBuzz.ConsoleApp
{
    /// <summary>
    /// Console entry point that runs the FizzBuzz detection on user input or a built-in example.
    /// </summary>
    public static class Program
    {
        private const string Example =
            "Mary had a little lamb\nLittle lamb, little lamb\n" +
            "Mary had a little lamb\nIt's fleece was white as snow";

        /// <summary>
        /// Reads a line of text (or uses the built-in example) and prints the result.
        /// </summary>
        public static void Main()
        {
            var detector = new FizzBuzzDetector();

            Console.WriteLine("Enter text (7-100 characters), or press Enter to use the example:");
            string? line = Console.ReadLine();
            string input = string.IsNullOrEmpty(line) ? Example : line;

            try
            {
                FizzBuzzResult result = detector.GetOverlappings(input);

                Console.WriteLine("output string:");
                Console.WriteLine(result.Output);
                Console.WriteLine();
                Console.WriteLine($"count: {result.Number}");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Invalid input: {ex.Message}");
            }
        }
    }
}