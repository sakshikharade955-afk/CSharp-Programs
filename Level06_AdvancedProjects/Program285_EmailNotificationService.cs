/*
Program 285: Email Notification Service
Level: Level 06 - Advanced Projects
Folder: Level06_AdvancedProjects
File Name: Program285_EmailNotificationService.cs

Description: Simulates sending email notifications through a service class.

Sample Input:
No input

Example Output:
Email to user@example.com: Welcome!

Explanation: A service class centralizes notification behavior behind a clear method.
*/
using System;

class EmailService285
{
    public void Send(string recipient, string message)
    {
        Console.WriteLine($"Email to {recipient}: {message}");
    }
}

class Program285_EmailNotificationService
{
    static void Main()
    {
        EmailService285 service = new EmailService285();
        service.Send("user@example.com", "Welcome!");
    }
}

