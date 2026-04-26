/*
Program 073: Palindrome Number Check
Level: Level 02 - Control Flow & Methods
Folder: Level02_ControlFlow_Methods
File Name: Program073_PalindromeNumberCheck.cs

Description: Checks whether a number reads the same forward and backward.

Sample Input:
1221

Example Output:
1221 is a palindrome number.

Explanation: The reversed number is compared with the original input.
*/
using System;

class Program073_PalindromeNumberCheck
{
    static void Main()
    {
        Console.Write("Enter a number: ");
        int original = int.Parse(Console.ReadLine() ?? "0");
        int number = Math.Abs(original);
        int reversed = 0;

        while (number > 0)
        {
            reversed = reversed * 10 + number % 10;
            number /= 10;
        }

        Console.WriteLine(Math.Abs(original) == reversed
            ? $"{original} is a palindrome number."
            : $"{original} is not a palindrome number.");
    }
}

