/*
Program 274: Tic Tac Toe Board Validator
Level: Level 06 - Advanced Projects
Folder: Level06_AdvancedProjects
File Name: Program274_TicTacToeBoardValidator.cs

Description: Checks a tic-tac-toe board for a winner.

Sample Input:
No input

Example Output:
Winner = X

Explanation: Rows, columns, and diagonals are checked for three matching symbols.
*/
using System;

class Program274_TicTacToeBoardValidator
{
    static char Winner(char[,] board)
    {
        for (int i = 0; i < 3; i++)
        {
            if (board[i, 0] != ' ' && board[i, 0] == board[i, 1] && board[i, 1] == board[i, 2])
                return board[i, 0];
            if (board[0, i] != ' ' && board[0, i] == board[1, i] && board[1, i] == board[2, i])
                return board[0, i];
        }

        if (board[0, 0] != ' ' && board[0, 0] == board[1, 1] && board[1, 1] == board[2, 2])
            return board[0, 0];
        if (board[0, 2] != ' ' && board[0, 2] == board[1, 1] && board[1, 1] == board[2, 0])
            return board[0, 2];

        return ' ';
    }

    static void Main()
    {
        char[,] board =
        {
            { 'X', 'O', 'O' },
            { ' ', 'X', ' ' },
            { 'O', ' ', 'X' }
        };

        Console.WriteLine($"Winner = {Winner(board)}");
    }
}

