/*
Program 074: Armstrong Number Check
Level: Level 02 - Control Flow & Methods
Folder: Level02_ControlFlow_Methods
File Name: Program074_ArmstrongNumberCheck.cs

Description: Checks whether a number is an Armstrong number.

Sample Input:
153

Example Output:
153 is an Armstrong number.

Explanation: Each digit is raised to the number of digits, summed, and compared with the original number.
*/
using System;

class Program074_ArmstrongNumberCheck
{
    static void Main()
    {
        Console.Write("Enter a non-negative integer: ");
        int original = int.Parse(Console.ReadLine() ?? "0");
        int digits = original.ToString().Length;
        int number = original;
        int sum = 0;

        while (number > 0)
        {
            int digit = number % 10;
            sum += (int)Math.Pow(digit, digits);
            number /= 10;
        }

        Console.WriteLine(sum == original
            ? $"{original} is an Armstrong number."
            : $"{original} is not an Armstrong number.");
    }
}

