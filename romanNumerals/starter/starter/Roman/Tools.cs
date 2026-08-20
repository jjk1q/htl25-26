
namespace Roman;

using System;
using System.Linq;

public static class Tools
{
    
    /// <summary>
    /// Prompts the user with <paramref name="message"/> until a valid integer is entered.
    /// </summary>
    /// <param name="message">The prompt shown to the user.</param>
    /// <returns>The number entered by the user.</returns>
    public static int ReadNumber(string message)
    {
        int number;
        bool isOk;
        do
        {
            Console.Write(message);
            isOk = int.TryParse(Console.ReadLine(), out number);
        } while (!isOk);

        return number;
    }
    public static int ReadRomanOrArabic(string message)
    {
        while (true)
        {
            Console.Write(message);
            string? input = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(input))
                continue;

            input = input.Trim().ToUpper();

            if (int.TryParse(input, out int number))
            {
                if (number >= 1 && number <= 3999)
                    return number;

                Console.WriteLine("Zahl muss zwischen 1 und 3999 liegen.");
                continue;
            }

            int value = RomanNumerals.ConvertFromRomanLiteral(input);
            if (value > 0 && RomanNumerals.ConvertToRomanLiteral(value) == input)
                return value;

            Console.WriteLine("Ungültige Eingabe.");
        }
    }

    public static string GetInputFromUser()
    {
        string? input;

        bool isOk = true;
        do
        {
            isOk = true;
            do
            {
                input = Console.ReadLine();
            }while(string.IsNullOrWhiteSpace(input));

            input = input.Trim().ToUpper();

            if(int.TryParse(input, out int number))
            {
                isOk = number >= 1 && number <= 15;
            }
            else if(input.All(c => "IVXLCDM".Contains(c)))
            {
                isOk = input.Length <= 15;
            }
            else
            {
                isOk = false;
            }

            if (!isOk)
                Console.WriteLine("Ungültige Eingabe.");
        }while(!isOk);
        return input;
    }

    /// <summary>
    /// Prompts the user with <paramref name="message"/> until a valid integer within the given range is entered.
    /// </summary>
    /// <param name="message">The prompt shown to the user.</param>
    /// <param name="max">The maximum accepted value, inclusive.</param>
    /// <param name="min">The minimum accepted value, inclusive.</param>
    /// <returns>The number entered by the user.</returns>
    public static int ReadNumber(string message, int max, int min)
    {
        int number;
        bool isOk;
        do
        {
            Console.Write($"{message} [{min}..{max}]: ");
            isOk = int.TryParse(Console.ReadLine(), out number) && number >= min && number <= max;
        } while (!isOk);

        return number;
    }

    /// <summary>
    /// Attempts to parse <paramref name="input"/> as an integer within the given range.
    /// </summary>
    /// <param name="input">The text to parse.</param>
    /// <param name="value">The parsed number, if successful.</param>
    /// <param name="max">The maximum accepted value, inclusive.</param>
    /// <param name="min">The minimum accepted value, inclusive.</param>
    /// <returns><see langword="true"/> if <paramref name="input"/> is a valid number within range; otherwise <see langword="false"/>.</returns>
    public static bool TryParse(string input, out int value, int max, int min)
    {
        input = input.Trim(' ');
        return int.TryParse(input, out value) && value >= min && value <= max;
    }

    /// <summary>
    /// Checks whether a value lies within the given inclusive range.
    /// </summary>
    /// <param name="value">The value to check.</param>
    /// <param name="max">The maximum accepted value, inclusive.</param>
    /// <param name="min">The minimum accepted value, inclusive.</param>
    /// <returns><see langword="true"/> if <paramref name="value"/> is within range; otherwise <see langword="false"/>.</returns>
    public static bool InRange(int value, int max, int min)
    {
        return value >= min && value <= max;
    }
}