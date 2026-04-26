/*
Program 094: Password Strength Basic
Level: Level 02 - Control Flow & Methods
Folder: Level02_ControlFlow_Methods
File Name: Program094_PasswordStrengthBasic.cs

Description: Performs a basic password strength check.

Sample Input:
Code2026

Example Output:
Password is strong.

Explanation: The method checks length, uppercase letters, lowercase letters, and digits.
*/
using System;

class Program094_PasswordStrengthBasic
{
    static bool IsStrongPassword(string password)
    {
        bool hasUpper = false;
        bool hasLower = false;
        bool hasDigit = false;

        foreach (char character in password)
        {
            hasUpper = hasUpper || char.IsUpper(character);
            hasLower = hasLower || char.IsLower(character);
            hasDigit = hasDigit || char.IsDigit(character);
        }

        return password.Length >= 8 && hasUpper && hasLower && hasDigit;
    }

    static void Main()
    {
        Console.Write("Enter password: ");
        string password = Console.ReadLine() ?? string.Empty;
        Console.WriteLine(IsStrongPassword(password) ? "Password is strong." : "Password is weak.");
    }
}

