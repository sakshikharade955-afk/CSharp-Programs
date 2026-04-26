/*
Program 061: Day Name Using Switch
Level: Level 02 - Control Flow & Methods
Folder: Level02_ControlFlow_Methods
File Name: Program061_DayNameUsingSwitch.cs

Description: Displays the day name for a number from 1 to 7.

Sample Input:
3

Example Output:
Day = Wednesday

Explanation: A switch expression maps numeric choices to day names.
*/
using System;

class Program061_DayNameUsingSwitch
{
    static void Main()
    {
        Console.Write("Enter day number (1-7): ");
        int day = int.Parse(Console.ReadLine() ?? "0");
        string name = day switch
        {
            1 => "Monday",
            2 => "Tuesday",
            3 => "Wednesday",
            4 => "Thursday",
            5 => "Friday",
            6 => "Saturday",
            7 => "Sunday",
            _ => "Invalid day"
        };
        Console.WriteLine($"Day = {name}");
    }
}

