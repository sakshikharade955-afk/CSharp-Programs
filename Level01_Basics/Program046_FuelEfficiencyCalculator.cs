/*
Program 046: Fuel Efficiency Calculator
Level: Level 01 - Basics
Folder: Level01_Basics
File Name: Program046_FuelEfficiencyCalculator.cs

Description: Calculates vehicle fuel efficiency in kilometers per liter.

Sample Input:
420
28

Example Output:
Fuel Efficiency = 15.00 km/l

Explanation: Fuel efficiency is distance traveled divided by fuel consumed.
*/
using System;

class Program046_FuelEfficiencyCalculator
{
    static void Main()
    {
        Console.Write("Enter distance traveled in kilometers: ");
        double distance = double.Parse(Console.ReadLine() ?? "0");
        Console.Write("Enter fuel used in liters: ");
        double fuel = double.Parse(Console.ReadLine() ?? "1");
        Console.WriteLine($"Fuel Efficiency = {distance / fuel:F2} km/l");
    }
}

