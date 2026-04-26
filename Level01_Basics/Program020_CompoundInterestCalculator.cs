/*
Program 020: Compound Interest Calculator
Level: Level 01 - Basics
Folder: Level01_Basics
File Name: Program020_CompoundInterestCalculator.cs

Description: Calculates compound interest with yearly compounding.

Sample Input:
1000
5
2

Example Output:
Compound Interest = 102.50

Explanation: Math.Pow raises the growth factor to the number of years.
*/
using System;

class Program020_CompoundInterestCalculator
{
    static void Main()
    {
        Console.Write("Enter principal: ");
        double principal = double.Parse(Console.ReadLine() ?? "0");
        Console.Write("Enter annual rate: ");
        double rate = double.Parse(Console.ReadLine() ?? "0");
        Console.Write("Enter time in years: ");
        double time = double.Parse(Console.ReadLine() ?? "0");

        double amount = principal * Math.Pow(1 + rate / 100, time);
        Console.WriteLine($"Compound Interest = {amount - principal:F2}");
    }
}

