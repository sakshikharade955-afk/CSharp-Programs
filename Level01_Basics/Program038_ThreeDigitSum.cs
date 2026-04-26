/*
Program 038: Three Digit Sum
Level: Level 01 - Basics
Folder: Level01_Basics
File Name: Program038_ThreeDigitSum.cs

Description: Calculates the sum of digits in a three-digit number.

Sample Input:
482

Example Output:
Digit Sum = 14

Explanation: Division and modulus extract hundreds, tens, and ones digits.
*/
using System;

class Program038_ThreeDigitSum
{
    static void Main()
    {
        Console.Write("Enter a three-digit number: ");
        int number = int.Parse(Console.ReadLine() ?? "0");
        int hundreds = number / 100;
        int tens = number / 10 % 10;
        int ones = number % 10;
        Console.WriteLine($"Digit Sum = {hundreds + tens + ones}");
    }
}

