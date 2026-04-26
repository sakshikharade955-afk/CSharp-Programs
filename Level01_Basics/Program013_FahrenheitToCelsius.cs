/*
Program 013: Fahrenheit to Celsius
Level: Level 01 - Basics
Folder: Level01_Basics
File Name: Program013_FahrenheitToCelsius.cs

Description: Converts a temperature from Fahrenheit to Celsius.

Sample Input:
98.6

Example Output:
98.60 F = 37.00 C

Explanation: The formula Celsius = (Fahrenheit - 32) * 5 / 9 converts the temperature scale.
*/
using System;

class Program013_FahrenheitToCelsius
{
    static void Main()
    {
        Console.Write("Enter temperature in Fahrenheit: ");
        double fahrenheit = double.Parse(Console.ReadLine() ?? "0");
        double celsius = (fahrenheit - 32) * 5 / 9;
        Console.WriteLine($"{fahrenheit:F2} F = {celsius:F2} C");
    }
}

