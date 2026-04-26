/*
Program 119: Constructor Overloading
Level: Level 03 - OOP
Folder: Level03_OOP
File Name: Program119_ConstructorOverloading.cs

Description: Demonstrates overloaded constructors in a Course class.

Sample Input:
No input

Example Output:
C# Basics - 10 hours
Advanced C# - 20 hours

Explanation: Constructor overloads allow objects to be initialized with different argument sets.
*/
using System;

class Course119
{
    public string Title { get; }
    public int Hours { get; }

    public Course119(string title)
    {
        Title = title;
        Hours = 10;
    }

    public Course119(string title, int hours)
    {
        Title = title;
        Hours = hours;
    }

    public void Display()
    {
        Console.WriteLine($"{Title} - {Hours} hours");
    }
}

class Program119_ConstructorOverloading
{
    static void Main()
    {
        Course119 beginner = new Course119("C# Basics");
        Course119 advanced = new Course119("Advanced C#", 20);
        beginner.Display();
        advanced.Display();
    }
}

