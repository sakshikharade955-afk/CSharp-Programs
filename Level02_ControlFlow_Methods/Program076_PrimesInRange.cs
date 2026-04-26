/*
Program 076: Primes in Range
Level: Level 02 - Control Flow & Methods
Folder: Level02_ControlFlow_Methods
File Name: Program076_PrimesInRange.cs

Description: Prints all prime numbers between two limits.

Sample Input:
10
20

Example Output:
11 13 17 19

Explanation: Each number in the range is tested for primality using a helper method.
*/
using System;

class Program076_PrimesInRange
{
    static bool IsPrime(int number)
    {
        if (number < 2)
            return false;

        for (int i = 2; i <= Math.Sqrt(number); i++)
            if (number % i == 0)
                return false;

        return true;
    }

    static void Main()
    {
        Console.Write("Enter start: ");
        int start = int.Parse(Console.ReadLine() ?? "0");
        Console.Write("Enter end: ");
        int end = int.Parse(Console.ReadLine() ?? "0");

        for (int number = start; number <= end; number++)
            if (IsPrime(number))
                Console.Write($"{number} ");

        Console.WriteLine();
    }
}

