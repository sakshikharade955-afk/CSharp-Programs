/*
Program 282: Command Pattern Demo
Level: Level 06 - Advanced Projects
Folder: Level06_AdvancedProjects
File Name: Program282_CommandPatternDemo.cs

Description: Demonstrates the command pattern with executable actions.

Sample Input:
No input

Example Output:
Light turned on.
Light turned off.

Explanation: Command objects encapsulate actions so callers can execute them uniformly.
*/
using System;
using System.Collections.Generic;

interface ICommand282
{
    void Execute();
}

class LightOnCommand282 : ICommand282
{
    public void Execute() => Console.WriteLine("Light turned on.");
}

class LightOffCommand282 : ICommand282
{
    public void Execute() => Console.WriteLine("Light turned off.");
}

class Program282_CommandPatternDemo
{
    static void Main()
    {
        List<ICommand282> commands = new List<ICommand282> { new LightOnCommand282(), new LightOffCommand282() };
        foreach (ICommand282 command in commands)
            command.Execute();
    }
}

