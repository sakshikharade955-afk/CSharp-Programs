/*
Program 126: Indexer Demo Week Schedule
Level: Level 03 - OOP
Folder: Level03_OOP
File Name: Program126_IndexerDemoWeekSchedule.cs

Description: Demonstrates an indexer for storing weekly tasks.

Sample Input:
No input

Example Output:
Monday Task = Team meeting

Explanation: An indexer lets an object be accessed using array-like syntax.
*/
using System;

class WeekSchedule126
{
    private readonly string[] tasks = new string[7];

    public string this[int index]
    {
        get => tasks[index];
        set => tasks[index] = value;
    }
}

class Program126_IndexerDemoWeekSchedule
{
    static void Main()
    {
        WeekSchedule126 schedule = new WeekSchedule126();
        schedule[0] = "Team meeting";
        Console.WriteLine($"Monday Task = {schedule[0]}");
    }
}

