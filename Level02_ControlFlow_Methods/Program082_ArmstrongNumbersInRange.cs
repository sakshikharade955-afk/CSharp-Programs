/*
Program 082: Armstrong Numbers in Range
Level: Level 02 - Control Flow & Methods
Folder: Level02_ControlFlow_Methods
File Name: Program082_ArmstrongNumbersInRange.cs

Description: Prints all Armstrong numbers within a given range.

Sample Input:
1
500

Example Output:
1 2 3 4 5 6 7 8 9 153 370 371 407

Explanation: A helper method tests each number before it is printed.
*/
using System;

class Program082_ArmstrongNumbersInRange
{
    static bool IsArmstrong(int number)
    {
        int digits = number.ToString().Length;
        int temp = number;
        int sum = 0;

        while (temp > 0)
        {
            sum += (int)Math.Pow(temp % 10, digits);
            temp /= 10;
        }

        return sum == number;
    }

    static void Main()
    {
        Console.Write("Enter start: ");
        int start = int.Parse(Console.ReadLine() ?? "0");
        Console.Write("Enter end: ");
        int end = int.Parse(Console.ReadLine() ?? "0");

        for (int number = start; number <= end; number++)
            if (IsArmstrong(number))
                Console.Write($"{number} ");

        Console.WriteLine();
    }
}

