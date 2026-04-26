/*
Program 063: Season Finder
Level: Level 02 - Control Flow & Methods
Folder: Level02_ControlFlow_Methods
File Name: Program063_SeasonFinder.cs

Description: Finds a general season from a month number.

Sample Input:
4

Example Output:
Season = Spring

Explanation: Pattern matching in a switch expression groups month numbers by season.
*/
using System;

class Program063_SeasonFinder
{
    static void Main()
    {
        Console.Write("Enter month number (1-12): ");
        int month = int.Parse(Console.ReadLine() ?? "0");
        string season = month switch
        {
            12 or 1 or 2 => "Winter",
            3 or 4 or 5 => "Spring",
            6 or 7 or 8 => "Summer",
            9 or 10 or 11 => "Autumn",
            _ => "Invalid month"
        };
        Console.WriteLine($"Season = {season}");
    }
}

