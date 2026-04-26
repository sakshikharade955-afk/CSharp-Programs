/*
Program 030: Seconds to Time Format
Level: Level 01 - Basics
Folder: Level01_Basics
File Name: Program030_SecondsToTimeFormat.cs

Description: Converts total seconds into hours, minutes, and seconds.

Sample Input:
3671

Example Output:
01:01:11

Explanation: Division and modulus separate a total second count into readable time parts.
*/
using System;

class Program030_SecondsToTimeFormat
{
    static void Main()
    {
        Console.Write("Enter total seconds: ");
        int totalSeconds = int.Parse(Console.ReadLine() ?? "0");
        int hours = totalSeconds / 3600;
        int minutes = totalSeconds % 3600 / 60;
        int seconds = totalSeconds % 60;
        Console.WriteLine($"{hours:D2}:{minutes:D2}:{seconds:D2}");
    }
}

