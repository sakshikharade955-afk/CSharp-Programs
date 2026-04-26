/*
Program 024: Kilometers to Miles
Level: Level 01 - Basics
Folder: Level01_Basics
File Name: Program024_KilometersToMiles.cs

Description: Converts distance from kilometers to miles.

Sample Input:
10

Example Output:
10.00 km = 6.21 miles

Explanation: One kilometer is approximately 0.621371 miles.
*/
using System;

class Program024_KilometersToMiles
{
    static void Main()
    {
        Console.Write("Enter kilometers: ");
        double kilometers = double.Parse(Console.ReadLine() ?? "0");
        Console.WriteLine($"{kilometers:F2} km = {kilometers * 0.621371:F2} miles");
    }
}

