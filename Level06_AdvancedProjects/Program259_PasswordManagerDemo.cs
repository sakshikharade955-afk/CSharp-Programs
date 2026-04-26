/*
Program 259: Password Manager Demo
Level: Level 06 - Advanced Projects
Folder: Level06_AdvancedProjects
File Name: Program259_PasswordManagerDemo.cs

Description: Stores and retrieves demo passwords from an in-memory vault.

Sample Input:
No input

Example Output:
Stored accounts: github, email
GitHub Password: gh-token-123

Explanation: A dictionary models key-based secure lookup; real apps should encrypt stored secrets.
*/
using System;
using System.Collections.Generic;

class Program259_PasswordManagerDemo
{
    static void Main()
    {
        Dictionary<string, string> vault = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["github"] = "gh-token-123",
            ["email"] = "mail-pass-456"
        };

        Console.WriteLine("Stored accounts: " + string.Join(", ", vault.Keys));
        Console.WriteLine($"GitHub Password: {vault["github"]}");
    }
}

