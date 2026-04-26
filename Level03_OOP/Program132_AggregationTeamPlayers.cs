/*
Program 132: Aggregation Team Players
Level: Level 03 - OOP
Folder: Level03_OOP
File Name: Program132_AggregationTeamPlayers.cs

Description: Demonstrates aggregation with a team containing player objects.

Sample Input:
No input

Example Output:
Team: Falcons
Players: Asha, Dev

Explanation: Aggregation represents a whole-part relationship where parts can exist independently.
*/
using System;
using System.Collections.Generic;

class Player132
{
    public string Name { get; }

    public Player132(string name)
    {
        Name = name;
    }
}

class Team132
{
    public string Name { get; }
    public List<Player132> Players { get; } = new List<Player132>();

    public Team132(string name)
    {
        Name = name;
    }
}

class Program132_AggregationTeamPlayers
{
    static void Main()
    {
        Team132 team = new Team132("Falcons");
        team.Players.Add(new Player132("Asha"));
        team.Players.Add(new Player132("Dev"));
        Console.WriteLine($"Team: {team.Name}");
        Console.WriteLine($"Players: {team.Players[0].Name}, {team.Players[1].Name}");
    }
}

