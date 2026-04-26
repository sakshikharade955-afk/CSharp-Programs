/*
Program 101: Basic Student Class
Level: Level 03 - OOP
Folder: Level03_OOP
File Name: Program101_BasicStudentClass.cs

Description: Creates a Student class and displays student details.

Sample Input:
Asha
21

Example Output:
Student Name: Asha
Age: 21

Explanation: A class groups related data and behavior into one reusable type.
*/
using System;

class Student101
{
    public string Name = string.Empty;
    public int Age;

    public void Display()
    {
        Console.WriteLine($"Student Name: {Name}");
        Console.WriteLine($"Age: {Age}");
    }
}

class Program101_BasicStudentClass
{
    static void Main()
    {
        Student101 student = new Student101();
        Console.Write("Enter student name: ");
        student.Name = Console.ReadLine() ?? string.Empty;
        Console.Write("Enter age: ");
        student.Age = int.Parse(Console.ReadLine() ?? "0");
        student.Display();
    }
}

