namespace Roman;

using System;
using System.CodeDom.Compiler;
using System.Text;

public static class RomanNumerals
{
    private record struct RomanValue(int Value, string Literal);
    /// <summary>
    /// Returns the roman numeral building blocks, ordered from the largest value to the smallest.
    /// </summary>
    /// <returns>The array of value/literal pairs used to build or parse roman numerals.</returns>
    private static RomanValue[] GetRomanLiteralParts()
    {
        return new RomanValue[]
        {
            new RomanValue(1000, "M"),
            new RomanValue(900,  "CM"),
            new RomanValue(500,  "D"),
            new RomanValue(400,  "CD"),
            new RomanValue(100,  "C"),
            new RomanValue(90,   "XC"),
            new RomanValue(50,   "L"),
            new RomanValue(40,   "XL"),
            new RomanValue(10,   "X"),
            new RomanValue(9,    "IX"),
            new RomanValue(5,    "V"),
            new RomanValue(4,    "IV"),
            new RomanValue(1,    "I"),
        };
    }

    /// <summary>
    /// Converts an integer into its roman numeral representation.
    /// </summary>
    /// <param name="number">The number to convert.</param>
    /// <returns>The roman numeral literal.</returns>
    public static string ConvertToRomanLiteral(int number)
    {
        
        string result = ""; //return value;

        foreach(var (value, literal) in GetRomanLiteralParts())
        {
            while(number >= value)
            {
                result += literal;
                number -= value;
            }
        }
        return result;
    }

    /// <summary>
    /// Converts a roman numeral literal into its integer value.
    /// </summary>
    /// <param name="roman">The roman numeral literal to convert.</param>
    /// <returns>The integer value.</returns>
    public static int ConvertFromRomanLiteral(string roman)
    {
        roman = roman.ToUpper();
        int result = 0;//return value;
        for(int i = 0; i < roman.Length; i++)
        {
            int current = LiteralToValue(roman[i]);
            int next = (i + 1 < roman.Length) ? LiteralToValue(roman[i + 1]) : 0;

            if(current < next)
            {
                result -= current;
            }
            else
            {
                result += current;
            }
        }
        return result; 
    }

    public static int LiteralToValue(char c)
    {
        var romans = GetRomanLiteralParts();

        for(int i = 0; i < romans.Length; i++)
        {
            if(c.ToString() == romans[i].Literal)
            {
                return romans[i].Value;
            }
        }
        return 0;
    }

}