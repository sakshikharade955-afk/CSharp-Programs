/*
Program 223: LINQ Top Three Scores
Level: Level 05 - File Handling, LINQ & Async
Folder: Level05_FileHandling_LINQ_Async
File Name: Program223_LinqTopThreeScores.cs

Description: Selects the top three scores from an array.

Sample Input:
No input

Example Output:
Top Scores: 98 92 88

Explanation: OrderByDescending sorts highest first, and Take limits the result.
*/
using System;
using System.Linq;

class Program223_LinqTopThreeScores
{
    static void Main()
    {
        int[] scores = { 76, 98, 81, 92, 88 };
        var topScores = scores.OrderByDescending(score => score).Take(3);

        Console.Write("Top Scores: ");
        foreach (int score in topScores)
            Console.Write($"{score} ");
        Console.WriteLine();
    }
}

