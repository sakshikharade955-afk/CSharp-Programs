/*
Program 134: Generic Box Class
Level: Level 03 - OOP
Folder: Level03_OOP
File Name: Program134_GenericBoxClass.cs

Description: Stores different data types using a generic Box class.

Sample Input:
No input

Example Output:
Number Box: 25
Text Box: CSharp

Explanation: Generics let one class work safely with different data types.
*/
using System;

class Box134<T>
{
    public T Value { get; }

    public Box134(T value)
    {
        Value = value;
    }
}

class Program134_GenericBoxClass
{
    static void Main()
    {
        Box134<int> numberBox = new Box134<int>(25);
        Box134<string> textBox = new Box134<string>("CSharp");
        Console.WriteLine($"Number Box: {numberBox.Value}");
        Console.WriteLine($"Text Box: {textBox.Value}");
    }
}

