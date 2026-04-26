/*
Program 120: Student Management OOP
Level: Level 03 - OOP
Folder: Level03_OOP
File Name: Program120_StudentManagementOOP.cs

Description: Creates a student object and calculates total and average marks.

Sample Input:
Neha
80
90
85

Example Output:
Student: Neha
Total = 255
Average = 85.00

Explanation: The Student class owns mark data and provides methods for calculated results.
*/
using System;

class Student120
{
    public string Name { get; set; } = string.Empty;
    public int Mark1 { get; set; }
    public int Mark2 { get; set; }
    public int Mark3 { get; set; }

    public int Total() => Mark1 + Mark2 + Mark3;
    public double Average() => Total() / 3.0;
}

class Program120_StudentManagementOOP
{
    static void Main()
    {
        Student120 student = new Student120();
        Console.Write("Enter student name: ");
        student.Name = Console.ReadLine() ?? string.Empty;
        Console.Write("Enter mark 1: ");
        student.Mark1 = int.Parse(Console.ReadLine() ?? "0");
        Console.Write("Enter mark 2: ");
        student.Mark2 = int.Parse(Console.ReadLine() ?? "0");
        Console.Write("Enter mark 3: ");
        student.Mark3 = int.Parse(Console.ReadLine() ?? "0");
        Console.WriteLine($"Student: {student.Name}");
        Console.WriteLine($"Total = {student.Total()}");
        Console.WriteLine($"Average = {student.Average():F2}");
    }
}

