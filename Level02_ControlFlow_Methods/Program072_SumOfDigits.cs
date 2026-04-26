/*
Program 072: Sum of Digits
Level: Level 02 - Control Flow & Methods
Folder: Level02_ControlFlow_Methods
File Name: Program072_SumOfDigits.cs

Description: Calculates the sum of all digits in an integer.

Sample Input:
4825

Example Output:
Digit Sum = 19

Explanation: Each last digit is extracted with modulus and added to a running total.
*/
using System;

class Program072_SumOfDigits
{
    static void Main()
    {
        Console.Write("Enter an integer: ");
        int number = Math.Abs(int.Parse(Console.ReadLine() ?? "0"));
        int sum = 0;

        while (number > 0)
        {
            sum += number % 10;
            number /= 10;
        }

        Console.WriteLine($"Digit Sum = {sum}");
    }
}

