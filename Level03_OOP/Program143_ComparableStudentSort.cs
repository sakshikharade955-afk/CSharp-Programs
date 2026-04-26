/*
Program 143: Comparable Student Sort
Level: Level 03 - OOP
Folder: Level03_OOP
File Name: Program143_ComparableStudentSort.cs

Description: Sorts students by marks using IComparable.

Sample Input:
No input

Example Output:
Maya - 92
Rohan - 81
Ira - 74

Explanation: IComparable defines how objects compare to each other during sorting.
*/
using System;
using System.Collections.Generic;

class Student143 : IComparable<Student143>
{
    public string Name { get; }
    public int Marks { get; }

    public Student143(string name, int marks)
    {
        Name = name;
        Marks = marks;
    }

    public int CompareTo(Student143? other)
    {
        return other == null ? -1 : other.Marks.CompareTo(Marks);
    }
}

class Program143_ComparableStudentSort
{
    static void Main()
    {
        List<Student143> students = new List<Student143>
        {
            new Student143("Ira", 74),
            new Student143("Maya", 92),
            new Student143("Rohan", 81)
        };

        students.Sort();

        foreach (Student143 student in students)
            Console.WriteLine($"{student.Name} - {student.Marks}");
    }
}

