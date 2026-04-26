/*
Program 100: Rock Paper Scissors
Level: Level 02 - Control Flow & Methods
Folder: Level02_ControlFlow_Methods
File Name: Program100_RockPaperScissors.cs

Description: Plays one round of rock, paper, scissors against a fixed computer choice.

Sample Input:
rock

Example Output:
Computer chose scissors.
You win!

Explanation: Conditional logic compares the player choice with the computer choice and determines the result.
*/
using System;

class Program100_RockPaperScissors
{
    static void Main()
    {
        const string computerChoice = "scissors";
        Console.Write("Enter rock, paper, or scissors: ");
        string playerChoice = (Console.ReadLine() ?? string.Empty).Trim().ToLower();

        Console.WriteLine($"Computer chose {computerChoice}.");

        if (playerChoice == computerChoice)
        {
            Console.WriteLine("It is a tie!");
        }
        else if (playerChoice == "rock" && computerChoice == "scissors" ||
                 playerChoice == "paper" && computerChoice == "rock" ||
                 playerChoice == "scissors" && computerChoice == "paper")
        {
            Console.WriteLine("You win!");
        }
        else if (playerChoice == "rock" || playerChoice == "paper" || playerChoice == "scissors")
        {
            Console.WriteLine("Computer wins!");
        }
        else
        {
            Console.WriteLine("Invalid choice.");
        }
    }
}

