/*
Program 039: Square and Cube
Level: Level 01 - Basics
Folder: Level01_Basics
File Name: Program039_SquareAndCube.cs

Description: Reads a number and displays its square and cube.

Sample Input:
4

Example Output:
Square = 16
Cube = 64

Explanation: Repeated multiplication is a direct way to calculate powers for small exponents.
*/
using System;

class Program039_SquareAndCube
{
    static void Main()
    {
        Console.Write("Enter a number: ");
        double number = double.Parse(Console.ReadLine() ?? "0");
        Console.WriteLine($"Square = {number * number}");
        Console.WriteLine($"Cube = {number * number * number}");
    }
}

