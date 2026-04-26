/*
Program 129: Sealed Class Demo
Level: Level 03 - OOP
Folder: Level03_OOP
File Name: Program129_SealedClassDemo.cs

Description: Demonstrates a sealed class that cannot be inherited.

Sample Input:
No input

Example Output:
Security token generated.

Explanation: Sealed classes prevent further inheritance when a type should remain final.
*/
using System;

sealed class SecurityToken129
{
    public string Generate() => "Security token generated.";
}

class Program129_SealedClassDemo
{
    static void Main()
    {
        SecurityToken129 token = new SecurityToken129();
        Console.WriteLine(token.Generate());
    }
}

