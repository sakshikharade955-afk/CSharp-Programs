/*
Program 028: Days to Weeks and Days
Level: Level 01 - Basics
Folder: Level01_Basics
File Name: Program028_DaysToWeeksAndDays.cs

Description: Converts a number of days into full weeks and remaining days.

Sample Input:
19

Example Output:
Weeks = 2
Days = 5

Explanation: Integer division gives complete weeks, and modulus gives leftover days.
*/
using System;

class Program028_DaysToWeeksAndDays
{
    static void Main()
    {
        Console.Write("Enter number of days: ");
        int totalDays = int.Parse(Console.ReadLine() ?? "0");
        Console.WriteLine($"Weeks = {totalDays / 7}");
        Console.WriteLine($"Days = {totalDays % 7}");
    }
}

