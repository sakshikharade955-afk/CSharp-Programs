/*
Program 022: Total Marks and Percentage
Level: Level 01 - Basics
Folder: Level01_Basics
File Name: Program022_TotalMarksPercentage.cs

Description: Calculates total marks and percentage for five subjects.

Sample Input:
78
85
91
66
80

Example Output:
Total = 400
Percentage = 80.00%

Explanation: Percentage is calculated by dividing obtained marks by maximum marks and multiplying by 100.
*/
using System;

class Program022_TotalMarksPercentage
{
    static void Main()
    {
        Console.Write("Subject 1 marks: ");
        double subject1 = double.Parse(Console.ReadLine() ?? "0");
        Console.Write("Subject 2 marks: ");
        double subject2 = double.Parse(Console.ReadLine() ?? "0");
        Console.Write("Subject 3 marks: ");
        double subject3 = double.Parse(Console.ReadLine() ?? "0");
        Console.Write("Subject 4 marks: ");
        double subject4 = double.Parse(Console.ReadLine() ?? "0");
        Console.Write("Subject 5 marks: ");
        double subject5 = double.Parse(Console.ReadLine() ?? "0");

        double total = subject1 + subject2 + subject3 + subject4 + subject5;
        double percentage = total / 500 * 100;
        Console.WriteLine($"Total = {total}");
        Console.WriteLine($"Percentage = {percentage:F2}%");
    }
}

