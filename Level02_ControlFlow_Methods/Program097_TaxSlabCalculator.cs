/*
Program 097: Tax Slab Calculator
Level: Level 02 - Control Flow & Methods
Folder: Level02_ControlFlow_Methods
File Name: Program097_TaxSlabCalculator.cs

Description: Calculates income tax using simple slab rates.

Sample Input:
75000

Example Output:
Tax = 10000.00

Explanation: Different portions of income are taxed at different rates using conditional logic.
*/
using System;

class Program097_TaxSlabCalculator
{
    static void Main()
    {
        Console.Write("Enter annual income: ");
        double income = double.Parse(Console.ReadLine() ?? "0");
        double tax;

        if (income <= 50000)
            tax = 0;
        else if (income <= 100000)
            tax = (income - 50000) * 0.20;
        else
            tax = 50000 * 0.20 + (income - 100000) * 0.30;

        Console.WriteLine($"Tax = {tax:F2}");
    }
}

