/*
Program 025: Miles to Kilometers
Level: Level 01 - Basics
Folder: Level01_Basics
File Name: Program025_MilesToKilometers.cs

Description: Converts distance from miles to kilometers.

Sample Input:
6.21

Example Output:
6.21 miles = 9.99 km

Explanation: One mile is approximately 1.60934 kilometers.
*/
using System;

class Program025_MilesToKilometers
{
    static void Main()
    {
        Console.Write("Enter miles: ");
        double miles = double.Parse(Console.ReadLine() ?? "0");
        Console.WriteLine($"{miles:F2} miles = {miles * 1.60934:F2} km");
    }
}

