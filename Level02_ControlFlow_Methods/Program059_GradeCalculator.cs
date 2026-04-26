/*
Program 059: Grade Calculator
Level: Level 02 - Control Flow & Methods
Folder: Level02_ControlFlow_Methods
File Name: Program059_GradeCalculator.cs

Description: Converts a numeric mark into a letter grade.

Sample Input:
86

Example Output:
Grade = B

Explanation: Ordered if-else conditions map mark ranges to grade labels.
*/
using System;

class Program059_GradeCalculator
{
    static void Main()
    {
        Console.Write("Enter marks out of 100: ");
        int marks = int.Parse(Console.ReadLine() ?? "0");

        if (marks >= 90)
            Console.WriteLine("Grade = A");
        else if (marks >= 80)
            Console.WriteLine("Grade = B");
        else if (marks >= 70)
            Console.WriteLine("Grade = C");
        else if (marks >= 60)
            Console.WriteLine("Grade = D");
        else
            Console.WriteLine("Grade = F");
    }
}

