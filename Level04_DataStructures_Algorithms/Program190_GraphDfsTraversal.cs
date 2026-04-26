/*
Program 190: Graph DFS Traversal
Level: Level 04 - Data Structures & Algorithms
Folder: Level04_DataStructures_Algorithms
File Name: Program190_GraphDfsTraversal.cs

Description: Performs depth-first traversal on a graph.

Sample Input:
No input

Example Output:
DFS: 0 1 3 2

Explanation: DFS explores as far as possible along each branch before backtracking.
*/
using System;
using System.Collections.Generic;

class Program190_GraphDfsTraversal
{
    static void Dfs(int node, Dictionary<int, List<int>> graph, HashSet<int> visited)
    {
        visited.Add(node);
        Console.Write($"{node} ");

        foreach (int neighbor in graph[node])
            if (!visited.Contains(neighbor))
                Dfs(neighbor, graph, visited);
    }

    static void Main()
    {
        Dictionary<int, List<int>> graph = new Dictionary<int, List<int>>
        {
            [0] = new List<int> { 1, 2 },
            [1] = new List<int> { 0, 3 },
            [2] = new List<int> { 0, 3 },
            [3] = new List<int> { 1, 2 }
        };

        Console.Write("DFS: ");
        Dfs(0, graph, new HashSet<int>());
        Console.WriteLine();
    }
}

