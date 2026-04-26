/*
Program 075: Prime Number Check
Level: Level 02 - Control Flow & Methods
Folder: Level02_ControlFlow_Methods
File Name: Program075_PrimeNumberCheck.cs

Description: Checks whether a number is prime.

Sample Input:
29

Example Output:
29 is prime.

Explanation: A number is prime if it has no divisors other than 1 and itself.
*/
using System;

class Program075_PrimeNumberCheck
{
    static void Main()
    {
        Console.Write("Enter a number: ");
        int number = int.Parse(Console.ReadLine() ?? "0");
        bool isPrime = number > 1;

        for (int i = 2; i <= Math.Sqrt(number); i++)
        {
            if (number % i == 0)
            {
                isPrime = false;
                break;
            }
        }

        Console.WriteLine(isPrime ? $"{number} is prime." : $"{number} is not prime.");
    }
}

