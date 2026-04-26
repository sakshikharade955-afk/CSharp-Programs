/*
Program 050: Current Date Formatter
Level: Level 01 - Basics
Folder: Level01_Basics
File Name: Program050_CurrentDateFormatter.cs

Description: Displays the current date in several common formats.

Example Output:
Short Date = 04/26/2026
Long Date = Sunday, April 26, 2026
ISO Date = 2026-04-26

Explanation: DateTime format strings control how dates are converted into readable text.
*/
using System;
using System.Globalization;

class Program050_CurrentDateFormatter
{
    static void Main()
    {
        DateTime today = DateTime.Now;
        CultureInfo culture = CultureInfo.GetCultureInfo("en-US");
        Console.WriteLine($"Short Date = {today.ToString("d", culture)}");
        Console.WriteLine($"Long Date = {today.ToString("D", culture)}");
        Console.WriteLine($"ISO Date = {today:yyyy-MM-dd}");
    }
}

