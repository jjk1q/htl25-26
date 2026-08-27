

using System;
using Roman;



Console.WriteLine("Roman Numerals Adder");
Console.WriteLine("========================");

int first  = Tools.ReadRomanOrArabic("Erste Zahl: ");
int second = Tools.ReadRomanOrArabic("Zweite Zahl: ");

int sum = first + second;

Console.WriteLine($"{RomanNumerals.ConvertToRomanLiteral(first)} + {RomanNumerals.ConvertToRomanLiteral(second)} = {RomanNumerals.ConvertToRomanLiteral(sum)}");
Console.WriteLine($"{first} + {second} = {sum}");

