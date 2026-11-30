namespace FizzBuzz.Core
{
    /// <summary>
    /// Result of a FizzBuzz detection
    /// </summary>
    /// <param name="Output">The output string for the fizzBuzz result</param>
    /// <param name="Number">The number of Fizz, Buzz and FizzBuzz detections</param>
    public sealed record FizzBuzzResult(string Output, int Number);
}
