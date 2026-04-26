/*
Program 023: Gross Salary Calculator
Level: Level 01 - Basics
Folder: Level01_Basics
File Name: Program023_GrossSalaryCalculator.cs

Description: Calculates gross salary using basic salary, house rent allowance, and dearness allowance.

Sample Input:
30000
20
10

Example Output:
Gross Salary = 39000.00

Explanation: Allowances are calculated as percentages of basic salary and added to it.
*/
using System;

class Program023_GrossSalaryCalculator
{
    static void Main()
    {
        Console.Write("Enter basic salary: ");
        double basicSalary = double.Parse(Console.ReadLine() ?? "0");
        Console.Write("Enter HRA percentage: ");
        double hraPercent = double.Parse(Console.ReadLine() ?? "0");
        Console.Write("Enter DA percentage: ");
        double daPercent = double.Parse(Console.ReadLine() ?? "0");

        double grossSalary = basicSalary + basicSalary * hraPercent / 100 + basicSalary * daPercent / 100;
        Console.WriteLine($"Gross Salary = {grossSalary:F2}");
    }
}

