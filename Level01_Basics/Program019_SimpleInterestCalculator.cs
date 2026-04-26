/*
Program 019: Simple Interest Calculator
Level: Level 01 - Basics
Folder: Level01_Basics
File Name: Program019_SimpleInterestCalculator.cs

Description: Calculates simple interest from principal, rate, and time.

Sample Input:
1000
5
2

Example Output:
Simple Interest = 100.00

Explanation: Simple interest is calculated as principal * rate * time / 100.
*/
using System;

class Program019_SimpleInterestCalculator
{
    static void Main()
    {
        Console.Write("Enter principal: ");
        double principal = double.Parse(Console.ReadLine() ?? "0");
        Console.Write("Enter annual rate: ");
        double rate = double.Parse(Console.ReadLine() ?? "0");
        Console.Write("Enter time in years: ");
        double time = double.Parse(Console.ReadLine() ?? "0");

        double interest = principal * rate * time / 100;
        Console.WriteLine($"Simple Interest = {interest:F2}");
    }
}

