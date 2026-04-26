/*
Program 084: Login Attempt Validator
Level: Level 02 - Control Flow & Methods
Folder: Level02_ControlFlow_Methods
File Name: Program084_LoginAttemptValidator.cs

Description: Allows up to three attempts to enter a correct password.

Sample Input:
test
hello
csharp123

Example Output:
Access denied.
Access denied.
Access granted.

Explanation: A loop limits repeated input attempts and stops early when the password is correct.
*/
using System;

class Program084_LoginAttemptValidator
{
    static void Main()
    {
        const string password = "csharp123";
        bool isAuthenticated = false;

        for (int attempt = 1; attempt <= 3; attempt++)
        {
            Console.Write("Enter password: ");
            string enteredPassword = Console.ReadLine() ?? string.Empty;

            if (enteredPassword == password)
            {
                isAuthenticated = true;
                break;
            }

            Console.WriteLine("Access denied.");
        }

        Console.WriteLine(isAuthenticated ? "Access granted." : "Account locked.");
    }
}

