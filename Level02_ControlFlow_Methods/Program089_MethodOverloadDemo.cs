/*
Program 089: Method Overload Demo
Level: Level 02 - Control Flow & Methods
Folder: Level02_ControlFlow_Methods
File Name: Program089_MethodOverloadDemo.cs

Description: Demonstrates method overloading by adding integers and decimal numbers.

Sample Input:
5
8
2.5
3.2

Example Output:
Integer Sum = 13
Decimal Sum = 5.70

Explanation: Overloaded methods share the same name but use different parameter types.
*/
using System;

class Program089_MethodOverloadDemo
{
    static int Add(int first, int second) => first + second;
    static double Add(double first, double second) => first + second;

    static void Main()
    {
        Console.Write("Enter first integer: ");
        int firstInteger = int.Parse(Console.ReadLine() ?? "0");
        Console.Write("Enter second integer: ");
        int secondInteger = int.Parse(Console.ReadLine() ?? "0");
        Console.Write("Enter first decimal: ");
        double firstDecimal = double.Parse(Console.ReadLine() ?? "0");
        Console.Write("Enter second decimal: ");
        double secondDecimal = double.Parse(Console.ReadLine() ?? "0");

        Console.WriteLine($"Integer Sum = {Add(firstInteger, secondInteger)}");
        Console.WriteLine($"Decimal Sum = {Add(firstDecimal, secondDecimal):F2}");
    }
}

