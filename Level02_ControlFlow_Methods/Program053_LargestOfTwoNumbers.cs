/*
Program 053: Largest of Two Numbers
Level: Level 02 - Control Flow & Methods
Folder: Level02_ControlFlow_Methods
File Name: Program053_LargestOfTwoNumbers.cs

Description: Compares two numbers and displays the larger value.

Sample Input:
42
35

Example Output:
Largest = 42

Explanation: A simple conditional expression selects the larger of two values.
*/
using System;

class Program053_LargestOfTwoNumbers
{
    static void Main()
    {
        Console.Write("Enter first number: ");
        int first = int.Parse(Console.ReadLine() ?? "0");
        Console.Write("Enter second number: ");
        int second = int.Parse(Console.ReadLine() ?? "0");
        Console.WriteLine($"Largest = {(first > second ? first : second)}");
    }
}

