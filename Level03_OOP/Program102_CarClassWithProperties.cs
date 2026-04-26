/*
Program 102: Car Class with Properties
Level: Level 03 - OOP
Folder: Level03_OOP
File Name: Program102_CarClassWithProperties.cs

Description: Uses auto-properties to store and display car information.

Sample Input:
Toyota
Corolla
2022

Example Output:
2022 Toyota Corolla

Explanation: Properties provide a clean way to expose object data.
*/
using System;

class Car102
{
    public string Make { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public int Year { get; set; }

    public string GetDescription()
    {
        return $"{Year} {Make} {Model}";
    }
}

class Program102_CarClassWithProperties
{
    static void Main()
    {
        Car102 car = new Car102();
        Console.Write("Enter make: ");
        car.Make = Console.ReadLine() ?? string.Empty;
        Console.Write("Enter model: ");
        car.Model = Console.ReadLine() ?? string.Empty;
        Console.Write("Enter year: ");
        car.Year = int.Parse(Console.ReadLine() ?? "0");
        Console.WriteLine(car.GetDescription());
    }
}

