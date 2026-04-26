/*
Program 078: Perfect Number Check
Level: Level 02 - Control Flow & Methods
Folder: Level02_ControlFlow_Methods
File Name: Program078_PerfectNumberCheck.cs

Description: Checks whether a number equals the sum of its proper divisors.

Sample Input:
28

Example Output:
28 is a perfect number.

Explanation: Proper divisors are positive divisors smaller than the number itself.
*/
using System;

class Program078_PerfectNumberCheck
{
    static void Main()
    {
        Console.Write("Enter a number: ");
        int number = int.Parse(Console.ReadLine() ?? "0");
        int divisorSum = 0;

        for (int i = 1; i <= number / 2; i++)
            if (number % i == 0)
                divisorSum += i;

        Console.WriteLine(divisorSum == number && number > 0
            ? $"{number} is a perfect number."
            : $"{number} is not a perfect number.");
    }
}

