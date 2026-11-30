using FizzBuzz.Core;
using System;
using Xunit;

namespace FizzBuzz.Tests
{
    public class FizzBuzzDetectorTests
    {
        private readonly FizzBuzzDetector _detector = new FizzBuzzDetector();

        [Fact]
        public void GetOverlappings_TaskExample_ReturnsExpectedResult()
        {
            const string input =
                "Mary had a little lamb\nLittle lamb, little lamb\n" +
                "Mary had a little lamb\nIt's fleece was white as snow";
            const string expected =
                "Mary had Fizz little Buzz\nFizz lamb, little Fizz\n" +
                "Buzz had Fizz little lamb\nFizzBuzz fleece was Fizz as Buzz";

            var result = _detector.GetOverlappings(input);

            Assert.Equal(expected, result.Output);
            Assert.Equal(9, result.Number);
        }

        [Fact]
        public void GetOverlappings_NullInput_Throws()
        {
            Assert.Throws<ArgumentNullException>(() => _detector.GetOverlappings(null!));
        }

        [Fact]
        public void GetOverlappings_TooShort_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>(
                () => _detector.GetOverlappings("a b c"));
        }

        [Fact]
        public void GetOverlappings_TooLong_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>(
                () => _detector.GetOverlappings(new string('a', 101)));
        }

        [Fact]
        public void GetOverlappings_SymbolsOnlyTokens_AreSkipped()
        {
            var result = _detector.GetOverlappings("a ! b c d e f");

            Assert.Equal("a ! b Fizz d Buzz Fizz", result.Output);
            Assert.Equal(3, result.Number);
        }

        [Fact]
        public void GetOverlappings_SurroundingPunctuation_IsPreserved()
        {
            var result = _detector.GetOverlappings("one two three, four five");

            Assert.Equal("one two Fizz, four Buzz", result.Output);
            Assert.Equal(2, result.Number);
        }

        [Fact]
        public void GetOverlappings_FifteenthWord_IsFizzBuzz()
        {
            var result = _detector.GetOverlappings("a b c d e f g h i j k l m n o");

            Assert.EndsWith("n FizzBuzz", result.Output);
            Assert.Equal(7, result.Number);
        }
    }
}
