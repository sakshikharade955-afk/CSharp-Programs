/*
Program 258: Expense Tracker
Level: Level 06 - Advanced Projects
Folder: Level06_AdvancedProjects
File Name: Program258_ExpenseTracker.cs

Description: Tracks expenses and summarizes spending by category.

Sample Input:
No input

Example Output:
Food = 450.00
Travel = 800.00

Explanation: Expenses are grouped by category and summed with LINQ.
*/
using System;
using System.Collections.Generic;
using System.Linq;

class Expense258
{
    public string Category { get; set; } = string.Empty;
    public decimal Amount { get; set; }
}

class Program258_ExpenseTracker
{
    static void Main()
    {
        List<Expense258> expenses = new List<Expense258>
        {
            new Expense258 { Category = "Food", Amount = 250 },
            new Expense258 { Category = "Travel", Amount = 800 },
            new Expense258 { Category = "Food", Amount = 200 }
        };

        foreach (var group in expenses.GroupBy(expense => expense.Category))
            Console.WriteLine($"{group.Key} = {group.Sum(expense => expense.Amount):F2}");
    }
}

