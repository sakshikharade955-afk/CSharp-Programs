/*
Program 071: Digit Count
Level: Level 02 - Control Flow & Methods
Folder: Level02_ControlFlow_Methods
File Name: Program071_DigitCount.cs

Description: Counts how many digits are in an integer.

Sample Input:
90812

Example Output:
Digit Count = 5

Explanation: The number is divided by 10 until no digits remain.
*/
using System;

class Program071_DigitCount
{
    static void Main()
    {
        Console.Write("Enter an integer: ");
        int number = Math.Abs(int.Parse(Console.ReadLine() ?? "0"));
        int count = number == 0 ? 1 : 0;

        while (number > 0)
        {
            count++;
            number /= 10;
        }

        Console.WriteLine($"Digit Count = {count}");
    }
}

