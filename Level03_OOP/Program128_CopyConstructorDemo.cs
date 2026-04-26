/*
Program 128: Copy Constructor Demo
Level: Level 03 - OOP
Folder: Level03_OOP
File Name: Program128_CopyConstructorDemo.cs

Description: Creates a copy of an object using a copy constructor.

Sample Input:
No input

Example Output:
Original: Blue
Copy: Blue

Explanation: A copy constructor initializes a new object from an existing object.
*/
using System;

class PaintColor128
{
    public string Name { get; }

    public PaintColor128(string name)
    {
        Name = name;
    }

    public PaintColor128(PaintColor128 other)
    {
        Name = other.Name;
    }
}

class Program128_CopyConstructorDemo
{
    static void Main()
    {
        PaintColor128 original = new PaintColor128("Blue");
        PaintColor128 copy = new PaintColor128(original);
        Console.WriteLine($"Original: {original.Name}");
        Console.WriteLine($"Copy: {copy.Name}");
    }
}

