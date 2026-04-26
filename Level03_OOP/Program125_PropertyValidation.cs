/*
Program 125: Property Validation
Level: Level 03 - OOP
Folder: Level03_OOP
File Name: Program125_PropertyValidation.cs

Description: Validates age before assigning it to a Person object.

Sample Input:
35

Example Output:
Age = 35

Explanation: A property setter protects the object from invalid values.
*/
using System;

class Person125
{
    private int age;

    public int Age
    {
        get => age;
        set => age = value >= 0 ? value : 0;
    }
}

class Program125_PropertyValidation
{
    static void Main()
    {
        Person125 person = new Person125();
        Console.Write("Enter age: ");
        person.Age = int.Parse(Console.ReadLine() ?? "0");
        Console.WriteLine($"Age = {person.Age}");
    }
}

