/*
Program 011: Swap Using Tuple Assignment
Level: Level 01 - Basics
Folder: Level01_Basics
File Name: Program011_SwapUsingTupleAssignment.cs

Description: Swaps two values using C# tuple assignment syntax.

Sample Input:
15
30

Example Output:
After Swap: first = 30, second = 15

Explanation: Tuple assignment allows two variables to exchange values in one readable statement.
*/
using System;

class Program011_SwapUsingTupleAssignment
{
    static void Main()
    {
        Console.Write("Enter first value: ");
        int first = int.Parse(Console.ReadLine() ?? "0");
        Console.Write("Enter second value: ");
        int second = int.Parse(Console.ReadLine() ?? "0");

        (first, second) = (second, first);
        Console.WriteLine($"After Swap: first = {first}, second = {second}");
    }
}

