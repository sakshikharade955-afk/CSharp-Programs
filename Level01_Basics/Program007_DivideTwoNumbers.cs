/*
Program 007: Divide Two Numbers
Level: Level 01 - Basics
Folder: Level01_Basics
File Name: Program007_DivideTwoNumbers.cs

Description: Reads two decimal numbers and divides the first by the second.

Sample Input:
22
7

Example Output:
Quotient = 3.14

Explanation: double values preserve fractional results during division.
*/
using System;

class Program007_DivideTwoNumbers
{
    static void Main()
    {
        Console.Write("Enter dividend: ");
        double dividend = double.Parse(Console.ReadLine() ?? "0");
        Console.Write("Enter divisor: ");
        double divisor = double.Parse(Console.ReadLine() ?? "1");
        Console.WriteLine($"Quotient = {dividend / divisor:F2}");
    }
}

