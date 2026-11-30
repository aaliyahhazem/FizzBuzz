using System;
using System.Text;

namespace FizzBuzz.Core
{
    /// <summary>
    /// Detects and replaces words in a string with "Fizz", "Buzz", or "FizzBuzz" based on their position in the sequence of words.
    /// </summary>
    public class FizzBuzzDetector
    {
        private const int MinLen = 7;
        private const int MaxLen = 100;


        /// <summary>
        /// Replaces words and counts the number of replacements made.
        /// </summary>
        /// <param name="input">The input string to process.</param>
        /// <returns>the output string and the count of replacements made</returns>
        public FizzBuzzResult GetOverlappings(string input)
        {
            Validate(input);

            var output = new StringBuilder(input.Length + 16);
            int wordNumber = 0;
            int count = 0;
            int pos = 0;

            while (pos < input.Length)
            {
                if (char.IsWhiteSpace(input[pos]))
                {
                    output.Append(input[pos]);
                    pos++;
                    continue;
                }
                
                int end = pos;
                
                while (end < input.Length && !char.IsWhiteSpace(input[end]))
                {
                    end++;
                }

                count += ProcessToken(input, pos, end, output, ref wordNumber);
                pos = end;
            }

            return new FizzBuzzResult(output.ToString(), count);
        }

        private static void Validate(string input)
        {
            if (input == null)
            {
                throw new ArgumentNullException(nameof(input), "Input cannot be null.");
            }

            if (input.Length < MinLen || input.Length > MaxLen)
            {
                throw new ArgumentOutOfRangeException(nameof(input), $"Input length must be between {MinLen} and {MaxLen} characters.");
            }
        }

        /// <summary>
        /// Processes a token in the input string and appends the appropriate replacement to the output.
        /// </summary>
        /// <param name="input">The input string.</param>
        /// <param name="start">The start index of the token.</param>
        /// <param name="end">The end index of the token.</param>
        /// <param name="output">The output string builder.</param>
        /// <param name="wordNumber">The position of the word in the sequence.</param>
        /// <returns>The number of replacements made.</returns>
        private static int ProcessToken(string input, int start, int end, StringBuilder output, ref int wordNumber)
        {
            int first = start;

            while (first < end && !char.IsLetterOrDigit(input[first]))
            {
                first++;
            }

            if (first == end)
            {
                output.Append(input, start, end - start);
                return 0;
            }

            int last = end - 1;

            while (!char.IsLetterOrDigit(input[last]))
            {
                last--;
            }

            wordNumber++;
            string? replacement = GetReplacement(wordNumber);

            if (replacement == null)
            {
                output.Append(input, start, end - start);
                return 0;
            }

            output.Append(input, start, first - start)
                  .Append(replacement)
                  .Append(input, last + 1, end - last - 1);
            return 1;
        }

        /// <summary>
        /// Determines the replacement string based on the word's position in the sequence.
        /// </summary>
        /// <param name="wordNumber">The position of the word in the sequence.</param>
        /// <returns>The replacement string, or null if no replacement is needed.</returns>
        private static string? GetReplacement(int wordNumber)
        {
            bool fizz = wordNumber % 3 == 0;
            bool buzz = wordNumber % 5 == 0;

            if (fizz && buzz)
            {
                return "FizzBuzz";
            }
            else if (fizz)
            {
                return "Fizz";
            }
            else if (buzz)
            {
                return "Buzz";
            }
            return null;
        }
    }
}
