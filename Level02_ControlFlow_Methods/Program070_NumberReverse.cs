/*
Program 070: Number Reverse
Level: Level 02 - Control Flow & Methods
Folder: Level02_ControlFlow_Methods
File Name: Program070_NumberReverse.cs

Description: Reverses the digits of an integer.

Sample Input:
1234

Example Output:
Reversed Number = 4321

Explanation: Repeated modulus and division remove digits from the end and build the reversed number.
*/
using System;

class Program070_NumberReverse
{
    static void Main()
    {
        Console.Write("Enter a number: ");
        int number = int.Parse(Console.ReadLine() ?? "0");
        int reversed = 0;

        while (number != 0)
        {
            reversed = reversed * 10 + number % 10;
            number /= 10;
        }

        Console.WriteLine($"Reversed Number = {reversed}");
    }
}

