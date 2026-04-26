/*
Program 189: Graph BFS Traversal
Level: Level 04 - Data Structures & Algorithms
Folder: Level04_DataStructures_Algorithms
File Name: Program189_GraphBfsTraversal.cs

Description: Performs breadth-first traversal on a graph.

Sample Input:
No input

Example Output:
BFS: 0 1 2 3

Explanation: BFS uses a queue to visit nodes level by level.
*/
using System;
using System.Collections.Generic;

class Program189_GraphBfsTraversal
{
    static void Main()
    {
        Dictionary<int, List<int>> graph = new Dictionary<int, List<int>>
        {
            [0] = new List<int> { 1, 2 },
            [1] = new List<int> { 0, 3 },
            [2] = new List<int> { 0, 3 },
            [3] = new List<int> { 1, 2 }
        };

        HashSet<int> visited = new HashSet<int>();
        Queue<int> queue = new Queue<int>();
        queue.Enqueue(0);
        visited.Add(0);

        Console.Write("BFS: ");
        while (queue.Count > 0)
        {
            int node = queue.Dequeue();
            Console.Write($"{node} ");

            foreach (int neighbor in graph[node])
            {
                if (visited.Add(neighbor))
                    queue.Enqueue(neighbor);
            }
        }
        Console.WriteLine();
    }
}

