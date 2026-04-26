/*
Program 049: Current Date Time Display
Level: Level 01 - Basics
Folder: Level01_Basics
File Name: Program049_CurrentDateTimeDisplay.cs

Description: Displays the current local date and time.

Example Output:
Current Date and Time = 4/26/2026 10:30:00 AM

Explanation: DateTime.Now retrieves the current date and time from the system clock.
*/
using System;

class Program049_CurrentDateTimeDisplay
{
    static void Main()
    {
        Console.WriteLine($"Current Date and Time = {DateTime.Now}");
    }
}

