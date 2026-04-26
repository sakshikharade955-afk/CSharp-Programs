/*
Program 147: Quiz Question Class
Level: Level 03 - OOP
Folder: Level03_OOP
File Name: Program147_QuizQuestionClass.cs

Description: Models a quiz question and checks the user's answer.

Sample Input:
B

Example Output:
Correct answer.

Explanation: The question object stores both prompt data and answer checking behavior.
*/
using System;

class QuizQuestion147
{
    public string Text { get; }
    public string CorrectAnswer { get; }

    public QuizQuestion147(string text, string correctAnswer)
    {
        Text = text;
        CorrectAnswer = correctAnswer;
    }

    public bool IsCorrect(string answer)
    {
        return string.Equals(answer.Trim(), CorrectAnswer, StringComparison.OrdinalIgnoreCase);
    }
}

class Program147_QuizQuestionClass
{
    static void Main()
    {
        QuizQuestion147 question = new QuizQuestion147("Which option represents C#? A. Python B. CSharp C. Java", "B");
        Console.WriteLine(question.Text);
        Console.Write("Enter answer: ");
        string answer = Console.ReadLine() ?? string.Empty;
        Console.WriteLine(question.IsCorrect(answer) ? "Correct answer." : "Wrong answer.");
    }
}

