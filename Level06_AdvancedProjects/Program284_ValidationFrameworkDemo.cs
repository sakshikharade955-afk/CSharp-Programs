/*
Program 284: Validation Framework Demo
Level: Level 06 - Advanced Projects
Folder: Level06_AdvancedProjects
File Name: Program284_ValidationFrameworkDemo.cs

Description: Validates a user registration model with reusable rules.

Sample Input:
No input

Example Output:
Validation Errors:
Email is required.

Explanation: Validation rules are collected and evaluated against an object.
*/
using System;
using System.Collections.Generic;

class UserRegistration284
{
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
}

class Program284_ValidationFrameworkDemo
{
    static void Main()
    {
        UserRegistration284 user = new UserRegistration284 { Name = "Asha", Email = "" };
        List<string> errors = new List<string>();

        if (string.IsNullOrWhiteSpace(user.Name))
            errors.Add("Name is required.");
        if (string.IsNullOrWhiteSpace(user.Email))
            errors.Add("Email is required.");

        Console.WriteLine("Validation Errors:");
        foreach (string error in errors)
            Console.WriteLine(error);
    }
}

