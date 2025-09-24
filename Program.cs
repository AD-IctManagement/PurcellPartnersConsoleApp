using System.Text.RegularExpressions;

/// <summary>
/// In C# create a console app that finds the Missing Number using SOLID principles
/// Description: Given an array containing numbers taken from the range 0 to n, find the one number that is missing from the array.
/// Input:
/// An array of integers number where nums contains n distinct numbers from the range 0 to n.
/// Output:
/// Return the missing number.
/// Examples:
/// Input: [3, 0, 1]
/// Output: 2
///
/// Input: [9, 6, 4, 2, 3, 5, 7, 0, 1]
/// Output: 8
///
/// Assumptions :
/// 1. The array will contain at least one number
/// 2. The user will provide the complete sequence to check for a missing number in, always contains a 0 value
/// </summary>
namespace PurcellPartnersConsoleApp
{

    /// <summary>
    /// Interface for class responsible for parsing the input string
    /// </summary>
    public interface IInputParser
    {
        /// <summary>
        /// Parse the input string into an integer array
        /// </summary>
        /// <param name="inputString">The input entered by the user</param>
        /// <returns>Validated and sorted array of integer values</returns>
        /// <exception cref="InvalidOperationException">If there is no input or no values in the input</exception>
        /// <exception cref="FormatException">If the input is not in a valid format or contains non-numeric chars</exception>
        int[] Parse(string? inputString);
    }
    /// <summary>
    /// Implementation for IInputParser interface, responsible for parsing the input string
    /// </summary>
    internal sealed class InputParser : IInputParser
    {
        /// <summary>
        /// Parse the input string into an integer array
        /// </summary>
        /// <param name="inputString">The input entered by the user</param>
        /// <returns>Validated and sorted array of integer values</returns>
        /// <exception cref="InvalidOperationException">If there is no input or no values in the input</exception>
        /// <exception cref="FormatException">If the input is not in a valid format or contains non-numeric chars</exception>
        public int[] Parse(string? inputString)
        {
            // Check we have input
            if (inputString == null)
                throw new InvalidOperationException("No input received.");
            // Clean and split the input
            string trimmed = inputString.Trim();
            // Check we have input
            if (!trimmed.StartsWith("[") && !trimmed.EndsWith("]"))
                throw new FormatException("Input is not in the correct format.");
            // Trim off the square brackets and remove any spaces from the input
            trimmed = trimmed.Substring(1, trimmed.Length - 2)
                .Replace(" ", "");
            // Split on commas
            string[] parts = Regex.Split(trimmed, ",");
            // Check some values where provided
            if (parts.Length == 0)
                throw new InvalidOperationException("No values where provided");
            // Get the integers
            List<int> list = [];
            foreach (string p in parts)
            {
                // Try and convert each part to an integer
                if (!int.TryParse(p, out int val))
                    throw new FormatException($"Cannot parse integer token '{p}'.");
                if(val < 0)
                    throw new InvalidOperationException("Input is not within acceptable range");

                // Add the integer value to the list
                list.Add(val);
            }
            // Sort the list into numerical order
            list.Sort();
            // Return the list of integer values
            return list.ToArray();
        }
    }

    /// <summary>
    /// Interface for class responsible for outputting messages to the user
    /// </summary>
    public interface IConsoleOutput
    {
        /// <summary>
        /// Write a message to the user
        /// </summary>
        /// <param name="message">The message to show the user</param>
        void Write(string message);
        /// <summary>
        /// Write an error message to the user in red text
        /// </summary>
        /// <param name="message">The exception to show the user</param>
        void WriteError(System.Exception exception);
    }
    /// <summary>
    /// Implementation for IConsoleOutput interface, responsible for outputting messages to the user
    /// </summary>
    public sealed class ConsoleOutput : IConsoleOutput
    {
        /// <summary>
        /// Write a message to the user
        /// </summary>
        /// <param name="message">The message to show the user</param>
        public void Write(string message) => Console.WriteLine(message);
        /// <summary>
        /// Write an error message to the user in red text
        /// </summary>
        /// <param name="message">The exception to show the user</param>
        public void WriteError(Exception exception)
        {
            ConsoleColor prev = Console.ForegroundColor;
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(exception.Message);
            Console.ForegroundColor = prev;
        }
    }

    /// <summary>
    /// Interface for class responsible for finding the missing number
    /// </summary>
    public interface IMissingNumberFinder
    {
        /// <summary>
        /// Find the missing number in an integer array
        /// </summary>
        /// <param name="numberArray">The array of ints to process</param>
        /// <returns>The missing number or null if no missing number is found</returns>
        int? FindMissing(int[] numberArray);
    }

    /// <summary>
    /// Implementation of IMissingNumberFinder interface, responsible for finding the missing number
    /// </summary>
    internal sealed class MissingNumberFinder : IMissingNumberFinder
    {
        /// <summary>
        /// Find the missing number in an integer array
        /// </summary>
        /// <param name="numberArray">The array of ints to process</param>
        /// <returns>The missing number or null if no missing number is found</returns>
        /// <exception cref="InvalidOperationException">The sorted array does not start at 0</exception>
        public int? FindMissing(int[] numberArray)
        {
            // Get the starting point
            int initialNumber = numberArray[0];
            // If the initial number is not 0, then this is the first missing number
            if (initialNumber != 0)
                return 0;
            // For each position in the array, check the number is as expected
            for (int pos = 1; pos < numberArray.Length; pos++)
            {
                int expectedNumber = initialNumber + pos;
                // If the number is not as expected, then return the expected number as the missing number
                if (numberArray[pos] != expectedNumber)
                    return expectedNumber;
            }
            // If we get here, then there is no missing number
            return null;
        }
    }

    /// <summary>
    /// High-level orchestration depends only on abstractions
    /// </summary>
    public sealed class MissingNumberService
    {
        /// <summary>
        /// The interface for finding the missing number
        /// </summary>
        private readonly IMissingNumberFinder _finder;
        /// <summary>
        /// The interface for validating the input array
        /// </summary>
        private readonly IInputParser _inputParser;
        /// <summary>
        /// The interface for outputting messages to the user
        /// </summary>
        private readonly IConsoleOutput _output;

        /// <summary>
        /// Constructor with dependency injection
        /// </summary>
        /// <param name="finder">The missing number finder</param>
        /// <param name="inputParser">The array validator</param>
        /// <param name="output">The output interface</param>
        /// <exception cref="ArgumentNullException">Throws exceptions on missing</exception>
        public MissingNumberService(IMissingNumberFinder? finder, IInputParser? inputParser, IConsoleOutput? output)
        {
            _finder = finder ?? throw new ArgumentNullException(nameof(finder));
            _inputParser = inputParser ?? throw new ArgumentNullException(nameof(inputParser));
            _output = output ?? throw new ArgumentNullException(nameof(output));
        }

        /// <summary>
        /// Process the provided input array
        /// </summary>
        /// <param name="numberArray"></param>
        /// <exception cref="InvalidOperationException"></exception>
        public void FindMissingNumber(string? line)
        {
            // Convert the input to an integer array
            int[] numberArray = _inputParser.Parse(line);
            int? missing = _finder.FindMissing(numberArray);
            if(missing is null)
                throw new InvalidOperationException("No missing number found.");
            else
                _output.Write($"Output: {missing}");
        }
    }

    /// <summary>
    /// The main program class
    /// </summary>
    internal class Program
    {
        /// <summary>
        /// Main entry point of the console application
        /// </summary>
        /// <param name="args"></param>
        private static void Main(string[] args)
        {
            // Create the instances of the classes we need, SOLID principles allow us to change the implementations easily
            MissingNumberFinder finder = new();
            InputParser parser = new();
            ConsoleOutput output = new();

            // Create the service using interface abstractions
            MissingNumberService service = new MissingNumberService(finder, parser, output);
            // Ask the user for input until they exit the program
            try
            {
                while (true)
                {
                    // Ask the user for input
                    Console.Write("Input: ");
                    string? line = Console.ReadLine();
                    // Find and display the missing number
                    service.FindMissingNumber(line);
                    // Insert a blank line before the next input
                    Console.Write("\n");
                }
            }
            catch (Exception ex)
            {
                // If there is an exception, then exit the program
                output.WriteError(ex);
            }
        }
    }
}