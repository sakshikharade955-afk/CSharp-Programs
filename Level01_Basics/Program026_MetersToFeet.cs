/*
Program 026: Meters to Feet
Level: Level 01 - Basics
Folder: Level01_Basics
File Name: Program026_MetersToFeet.cs

Description: Converts a length from meters to feet.

Sample Input:
3

Example Output:
3.00 meters = 9.84 feet

Explanation: Multiplying meters by 3.28084 gives the equivalent length in feet.
*/
using System;

class Program026_MetersToFeet
{
    static void Main()
    {
        Console.Write("Enter meters: ");
        double meters = double.Parse(Console.ReadLine() ?? "0");
        Console.WriteLine($"{meters:F2} meters = {meters * 3.28084:F2} feet");
    }
}

