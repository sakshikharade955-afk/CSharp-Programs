/*
Program 098: Shipping Cost Calculator
Level: Level 02 - Control Flow & Methods
Folder: Level02_ControlFlow_Methods
File Name: Program098_ShippingCostCalculator.cs

Description: Calculates shipping cost based on package weight.

Sample Input:
7.5

Example Output:
Shipping Cost = 12.50

Explanation: Weight ranges determine the final shipping charge.
*/
using System;

class Program098_ShippingCostCalculator
{
    static void Main()
    {
        Console.Write("Enter package weight in kilograms: ");
        double weight = double.Parse(Console.ReadLine() ?? "0");
        double cost;

        if (weight <= 1)
            cost = 5;
        else if (weight <= 5)
            cost = 8;
        else if (weight <= 10)
            cost = 12.5;
        else
            cost = 20 + (weight - 10) * 1.5;

        Console.WriteLine($"Shipping Cost = {cost:F2}");
    }
}

