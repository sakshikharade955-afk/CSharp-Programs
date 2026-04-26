/*
Program 148: Notification Polymorphism
Level: Level 03 - OOP
Folder: Level03_OOP
File Name: Program148_NotificationPolymorphism.cs

Description: Sends notifications using polymorphic message classes.

Sample Input:
No input

Example Output:
Email sent: Welcome!
SMS sent: Your code is 1234

Explanation: A common base type lets different notification classes be handled uniformly.
*/
using System;
using System.Collections.Generic;

abstract class Notification148
{
    public abstract void Send();
}

class EmailNotification148 : Notification148
{
    public override void Send()
    {
        Console.WriteLine("Email sent: Welcome!");
    }
}

class SmsNotification148 : Notification148
{
    public override void Send()
    {
        Console.WriteLine("SMS sent: Your code is 1234");
    }
}

class Program148_NotificationPolymorphism
{
    static void Main()
    {
        List<Notification148> notifications = new List<Notification148>
        {
            new EmailNotification148(),
            new SmsNotification148()
        };

        foreach (Notification148 notification in notifications)
            notification.Send();
    }
}

