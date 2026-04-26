/*
Program 047: Sales Tax Calculator
Level: Level 01 - Basics
Folder: Level01_Basics
File Name: Program047_SalesTaxCalculator.cs

Description: Calculates sales tax and final price from a product price and tax rate.

Sample Input:
200
8

Example Output:
Tax = 16.00
Final Price = 216.00

Explanation: Tax is calculated as price multiplied by tax percentage divided by 100.
*/
using System;

class Program047_SalesTaxCalculator
{
    static void Main()
    {
        Console.Write("Enter product price: ");
        double price = double.Parse(Console.ReadLine() ?? "0");
        Console.Write("Enter tax percentage: ");
        double taxPercent = double.Parse(Console.ReadLine() ?? "0");
        double tax = price * taxPercent / 100;
        Console.WriteLine($"Tax = {tax:F2}");
        Console.WriteLine($"Final Price = {price + tax:F2}");
    }
}

