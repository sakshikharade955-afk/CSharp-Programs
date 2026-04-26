/*
Program 290: Simple Plugin System
Level: Level 06 - Advanced Projects
Folder: Level06_AdvancedProjects
File Name: Program290_SimplePluginSystem.cs

Description: Runs multiple plugin-style components through a shared interface.

Sample Input:
No input

Example Output:
Audit plugin executed.
Export plugin executed.

Explanation: Interfaces allow interchangeable plugin classes to be discovered and executed uniformly.
*/
using System;
using System.Collections.Generic;

interface IPlugin290
{
    void Execute();
}

class AuditPlugin290 : IPlugin290
{
    public void Execute() => Console.WriteLine("Audit plugin executed.");
}

class ExportPlugin290 : IPlugin290
{
    public void Execute() => Console.WriteLine("Export plugin executed.");
}

class Program290_SimplePluginSystem
{
    static void Main()
    {
        List<IPlugin290> plugins = new List<IPlugin290> { new AuditPlugin290(), new ExportPlugin290() };
        foreach (IPlugin290 plugin in plugins)
            plugin.Execute();
    }
}

