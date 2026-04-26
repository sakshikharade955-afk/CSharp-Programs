/*
Program 088: Method Based Temperature Converter
Level: Level 02 - Control Flow & Methods
Folder: Level02_ControlFlow_Methods
File Name: Program088_MethodBasedTemperatureConverter.cs

Description: Converts temperatures using dedicated conversion methods.

Sample Input:
1
100

Example Output:
Converted = 212.00 F

Explanation: Conversion formulas are placed in methods to make the menu logic cleaner.
*/
using System;

class Program088_MethodBasedTemperatureConverter
{
    static double CelsiusToFahrenheit(double celsius) => celsius * 9 / 5 + 32;
    static double FahrenheitToCelsius(double fahrenheit) => (fahrenheit - 32) * 5 / 9;

    static void Main()
    {
        Console.WriteLine("1. Celsius to Fahrenheit  2. Fahrenheit to Celsius");
        Console.Write("Choose conversion: ");
        int choice = int.Parse(Console.ReadLine() ?? "0");
        Console.Write("Enter temperature: ");
        double temperature = double.Parse(Console.ReadLine() ?? "0");

        if (choice == 1)
            Console.WriteLine($"Converted = {CelsiusToFahrenheit(temperature):F2} F");
        else if (choice == 2)
            Console.WriteLine($"Converted = {FahrenheitToCelsius(temperature):F2} C");
        else
            Console.WriteLine("Invalid choice.");
    }
}

