/*
Program 099: Menu Driven Unit Converter
Level: Level 02 - Control Flow & Methods
Folder: Level02_ControlFlow_Methods
File Name: Program099_MenuDrivenUnitConverter.cs

Description: Converts between selected length units using a menu.

Sample Input:
3
12

Example Output:
Converted Value = 144.00 inches

Explanation: A switch expression applies the formula for the chosen unit conversion.
*/
using System;

class Program099_MenuDrivenUnitConverter
{
    static void Main()
    {
        Console.WriteLine("1. Meters to Centimeters");
        Console.WriteLine("2. Centimeters to Meters");
        Console.WriteLine("3. Feet to Inches");
        Console.WriteLine("4. Inches to Feet");
        Console.Write("Choose conversion: ");
        int choice = int.Parse(Console.ReadLine() ?? "0");
        Console.Write("Enter value: ");
        double value = double.Parse(Console.ReadLine() ?? "0");

        string result = choice switch
        {
            1 => $"Converted Value = {value * 100:F2} centimeters",
            2 => $"Converted Value = {value / 100:F2} meters",
            3 => $"Converted Value = {value * 12:F2} inches",
            4 => $"Converted Value = {value / 12:F2} feet",
            _ => "Invalid conversion."
        };

        Console.WriteLine(result);
    }
}

