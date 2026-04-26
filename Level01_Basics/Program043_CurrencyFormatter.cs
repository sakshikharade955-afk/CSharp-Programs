/*
Program 043: Currency Formatter
Level: Level 01 - Basics
Folder: Level01_Basics
File Name: Program043_CurrencyFormatter.cs

Description: Formats a decimal amount as currency.

Sample Input:
2499.5

Example Output:
Formatted Amount = $2,499.50

Explanation: The C format specifier displays a number using the current culture's currency pattern.
*/
using System;
using System.Globalization;

class Program043_CurrencyFormatter
{
    static void Main()
    {
        Console.Write("Enter amount: ");
        decimal amount = decimal.Parse(Console.ReadLine() ?? "0");
        Console.WriteLine($"Formatted Amount = {amount.ToString("C", CultureInfo.GetCultureInfo("en-US"))}");
    }
}

