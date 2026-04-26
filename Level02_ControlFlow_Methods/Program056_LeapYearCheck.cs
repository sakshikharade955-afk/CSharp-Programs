/*
Program 056: Leap Year Check
Level: Level 02 - Control Flow & Methods
Folder: Level02_ControlFlow_Methods
File Name: Program056_LeapYearCheck.cs

Description: Checks whether a year is a leap year.

Sample Input:
2024

Example Output:
2024 is a leap year.

Explanation: Leap years are divisible by 4, except century years must also be divisible by 400.
*/
using System;

class Program056_LeapYearCheck
{
    static void Main()
    {
        Console.Write("Enter year: ");
        int year = int.Parse(Console.ReadLine() ?? "0");
        bool isLeap = year % 400 == 0 || year % 4 == 0 && year % 100 != 0;
        Console.WriteLine(isLeap ? $"{year} is a leap year." : $"{year} is not a leap year.");
    }
}

