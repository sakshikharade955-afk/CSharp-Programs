/*
Program 136: Record Person Demo
Level: Level 03 - OOP
Folder: Level03_OOP
File Name: Program136_RecordPersonDemo.cs

Description: Uses a record to represent immutable person data.

Sample Input:
No input

Example Output:
Person136 { Name = Kavya, Age = 28 }

Explanation: Records provide compact syntax for immutable data-focused types.
*/
using System;

record Person136(string Name, int Age);

class Program136_RecordPersonDemo
{
    static void Main()
    {
        Person136 person = new Person136("Kavya", 28);
        Console.WriteLine(person);
    }
}

