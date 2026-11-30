# FizzBuzz

Replaces every 3rd word with Fizz, every 5th with Buzz, and every 15th with FizzBuzz.

## Structure
- `FizzBuzz.Core`: `FizzBuzzDetector` and `FizzBuzzResult`
- `FizzBuzz.Console`: console app to try it manually
- `FizzBuzz.Tests`: xUnit tests

## Requirements
- .NET SDK 10

## Build, test, run
    dotnet build
    dotnet test
    dotnet run --project FizzBuzz.Console

Press Enter at the prompt to use the example from the task (expected count: 9).