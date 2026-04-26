/*
Program 095: Email Format Basic Check
Level: Level 02 - Control Flow & Methods
Folder: Level02_ControlFlow_Methods
File Name: Program095_EmailFormatBasicCheck.cs

Description: Performs a basic email format validation.

Sample Input:
student@example.com

Example Output:
Email format looks valid.

Explanation: The method checks for one at-sign and a dot after the at-sign.
*/
using System;

class Program095_EmailFormatBasicCheck
{
    static bool LooksLikeEmail(string email)
    {
        int atIndex = email.IndexOf('@');
        int lastAtIndex = email.LastIndexOf('@');
        int dotAfterAt = email.IndexOf('.', atIndex + 1);
        return atIndex > 0 && atIndex == lastAtIndex && dotAfterAt > atIndex + 1 && dotAfterAt < email.Length - 1;
    }

    static void Main()
    {
        Console.Write("Enter email: ");
        string email = Console.ReadLine() ?? string.Empty;
        Console.WriteLine(LooksLikeEmail(email) ? "Email format looks valid." : "Email format is invalid.");
    }
}

