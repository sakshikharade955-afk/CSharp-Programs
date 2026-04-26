/*
Program 051: Even Odd Check
Level: Level 02 - Control Flow & Methods
Folder: Level02_ControlFlow_Methods
File Name: Program051_EvenOddCheck.cs

Description: Checks whether an integer is even or odd.

Sample Input:
17

Example Output:
17 is odd.

Explanation: The modulus operator checks whether a number leaves a remainder when divided by 2.
*/
using System;

class Program051_EvenOddCheck
{
    static void Main()
    {
        Console.Write("Enter an integer: ");
        int number = int.Parse(Console.ReadLine() ?? "0");
        Console.WriteLine(number % 2 == 0 ? $"{number} is even." : $"{number} is odd.");
    }
}

