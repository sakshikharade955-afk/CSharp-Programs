/*
Program 130: Partial Class Demo
Level: Level 03 - OOP
Folder: Level03_OOP
File Name: Program130_PartialClassDemo.cs

Description: Demonstrates a partial class split into two declarations.

Sample Input:
No input

Example Output:
Profile: Isha, isha@example.com

Explanation: Partial classes allow one class definition to be split across multiple declarations.
*/
using System;

partial class UserProfile130
{
    public string Name { get; set; } = string.Empty;
}

partial class UserProfile130
{
    public string Email { get; set; } = string.Empty;

    public void Display()
    {
        Console.WriteLine($"Profile: {Name}, {Email}");
    }
}

class Program130_PartialClassDemo
{
    static void Main()
    {
        UserProfile130 profile = new UserProfile130 { Name = "Isha", Email = "isha@example.com" };
        profile.Display();
    }
}

