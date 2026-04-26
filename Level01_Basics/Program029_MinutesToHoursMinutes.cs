/*
Program 029: Minutes to Hours and Minutes
Level: Level 01 - Basics
Folder: Level01_Basics
File Name: Program029_MinutesToHoursMinutes.cs

Description: Converts total minutes into hours and remaining minutes.

Sample Input:
135

Example Output:
Hours = 2
Minutes = 15

Explanation: Integer division and modulus split total minutes into time units.
*/
using System;

class Program029_MinutesToHoursMinutes
{
    static void Main()
    {
        Console.Write("Enter total minutes: ");
        int totalMinutes = int.Parse(Console.ReadLine() ?? "0");
        Console.WriteLine($"Hours = {totalMinutes / 60}");
        Console.WriteLine($"Minutes = {totalMinutes % 60}");
    }
}

