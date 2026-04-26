/*
Program 045: Speed Calculator
Level: Level 01 - Basics
Folder: Level01_Basics
File Name: Program045_SpeedCalculator.cs

Description: Calculates speed from distance and time.

Sample Input:
150
3

Example Output:
Speed = 50.00 km/h

Explanation: Speed is calculated by dividing distance by time.
*/
using System;

class Program045_SpeedCalculator
{
    static void Main()
    {
        Console.Write("Enter distance in kilometers: ");
        double distance = double.Parse(Console.ReadLine() ?? "0");
        Console.Write("Enter time in hours: ");
        double time = double.Parse(Console.ReadLine() ?? "1");
        Console.WriteLine($"Speed = {distance / time:F2} km/h");
    }
}

