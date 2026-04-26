/*
Program 079: Strong Number Check
Level: Level 02 - Control Flow & Methods
Folder: Level02_ControlFlow_Methods
File Name: Program079_StrongNumberCheck.cs

Description: Checks whether a number equals the sum of factorials of its digits.

Sample Input:
145

Example Output:
145 is a strong number.

Explanation: Each digit's factorial is calculated and added before comparing with the original number.
*/
using System;

class Program079_StrongNumberCheck
{
    static int Factorial(int digit)
    {
        int result = 1;
        for (int i = 2; i <= digit; i++)
            result *= i;
        return result;
    }

    static void Main()
    {
        Console.Write("Enter a number: ");
        int original = int.Parse(Console.ReadLine() ?? "0");
        int number = original;
        int sum = 0;

        while (number > 0)
        {
            sum += Factorial(number % 10);
            number /= 10;
        }

        Console.WriteLine(sum == original
            ? $"{original} is a strong number."
            : $"{original} is not a strong number.");
    }
}

