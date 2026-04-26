/*
Program 273: Quiz Application
Level: Level 06 - Advanced Projects
Folder: Level06_AdvancedProjects
File Name: Program273_QuizApplication.cs

Description: Runs a short quiz and calculates the final score.

Sample Input:
B
A

Example Output:
Score = 2/2

Explanation: Question objects store prompts and answers, and the app counts correct responses.
*/
using System;
using System.Collections.Generic;

class QuizQuestion273
{
    public string Prompt { get; set; } = string.Empty;
    public string Answer { get; set; } = string.Empty;
}

class Program273_QuizApplication
{
    static void Main()
    {
        List<QuizQuestion273> questions = new List<QuizQuestion273>
        {
            new QuizQuestion273 { Prompt = "C# runs on which platform? A JVM B .NET", Answer = "B" },
            new QuizQuestion273 { Prompt = "Which keyword creates a class? A class B method", Answer = "A" }
        };

        int score = 0;
        foreach (QuizQuestion273 question in questions)
        {
            Console.WriteLine(question.Prompt);
            string answer = Console.ReadLine() ?? string.Empty;
            if (string.Equals(answer.Trim(), question.Answer, StringComparison.OrdinalIgnoreCase))
                score++;
        }

        Console.WriteLine($"Score = {score}/{questions.Count}");
    }
}

