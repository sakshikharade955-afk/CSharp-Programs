/*
Program 062: Month Name Using Switch
Level: Level 02 - Control Flow & Methods
Folder: Level02_ControlFlow_Methods
File Name: Program062_MonthNameUsingSwitch.cs

Description: Displays the month name for a number from 1 to 12.

Sample Input:
11

Example Output:
Month = November

Explanation: A switch expression gives a clean alternative to many if-else conditions.
*/
using System;

class Program062_MonthNameUsingSwitch
{
    static void Main()
    {
        Console.Write("Enter month number (1-12): ");
        int month = int.Parse(Console.ReadLine() ?? "0");
        string name = month switch
        {
            1 => "January",
            2 => "February",
            3 => "March",
            4 => "April",
            5 => "May",
            6 => "June",
            7 => "July",
            8 => "August",
            9 => "September",
            10 => "October",
            11 => "November",
            12 => "December",
            _ => "Invalid month"
        };
        Console.WriteLine($"Month = {name}");
    }
}

