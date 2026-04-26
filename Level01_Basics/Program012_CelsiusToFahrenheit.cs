/*
Program 012: Celsius to Fahrenheit
Level: Level 01 - Basics
Folder: Level01_Basics
File Name: Program012_CelsiusToFahrenheit.cs

Description: Converts a temperature from Celsius to Fahrenheit.

Sample Input:
37

Example Output:
37.00 C = 98.60 F

Explanation: The formula Fahrenheit = Celsius * 9 / 5 + 32 converts the temperature scale.
*/
using System;

class Program012_CelsiusToFahrenheit
{
    static void Main()
    {
        Console.Write("Enter temperature in Celsius: ");
        double celsius = double.Parse(Console.ReadLine() ?? "0");
        double fahrenheit = celsius * 9 / 5 + 32;
        Console.WriteLine($"{celsius:F2} C = {fahrenheit:F2} F");
    }
}

