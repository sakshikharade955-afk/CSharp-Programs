/*
Program 299: Data Migration Simulator
Level: Level 06 - Advanced Projects
Folder: Level06_AdvancedProjects
File Name: Program299_DataMigrationSimulator.cs

Description: Simulates migrating records from an old format to a new format.

Sample Input:
No input

Example Output:
Migrated Records = 2
1:Asha:Active
2:Dev:Active

Explanation: Source records are projected into a new record shape with default fields.
*/
using System;
using System.Collections.Generic;
using System.Linq;

class OldUser299
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}

class NewUser299
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
}

class Program299_DataMigrationSimulator
{
    static void Main()
    {
        List<OldUser299> oldUsers = new List<OldUser299>
        {
            new OldUser299 { Id = 1, Name = "Asha" },
            new OldUser299 { Id = 2, Name = "Dev" }
        };

        List<NewUser299> newUsers = oldUsers
            .Select(user => new NewUser299 { Id = user.Id, Name = user.Name, Status = "Active" })
            .ToList();

        Console.WriteLine($"Migrated Records = {newUsers.Count}");
        foreach (NewUser299 user in newUsers)
            Console.WriteLine($"{user.Id}:{user.Name}:{user.Status}");
    }
}

