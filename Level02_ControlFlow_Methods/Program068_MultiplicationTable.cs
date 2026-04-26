/*
Program 068: Multiplication Table
Level: Level 02 - Control Flow & Methods
Folder: Level02_ControlFlow_Methods
File Name: Program068_MultiplicationTable.cs

Description: Prints the multiplication table for a selected number.

Sample Input:
6

Example Output:
6 x 1 = 6
6 x 2 = 12
...
6 x 10 = 60

Explanation: A for loop multiplies the input number by values from 1 through 10.
*/
using System;

class Program068_MultiplicationTable
{
    static void Main()
    {
        Console.Write("Enter number: ");
        int number = int.Parse(Console.ReadLine() ?? "0");

        for (int i = 1; i <= 10; i++)
            Console.WriteLine($"{number} x {i} = {number * i}");
    }
}

