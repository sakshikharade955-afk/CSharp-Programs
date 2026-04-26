/*
Program 262: Banking Transaction System
Level: Level 06 - Advanced Projects
Folder: Level06_AdvancedProjects
File Name: Program262_BankingTransactionSystem.cs

Description: Simulates deposits, withdrawals, and transaction history for a bank account.

Sample Input:
No input

Example Output:
Balance = 1200.00
Transactions = 3

Explanation: Encapsulation keeps balance changes inside account methods and records each transaction.
*/
using System;
using System.Collections.Generic;

class BankAccount262
{
    private decimal balance;
    private readonly List<string> transactions = new List<string>();

    public void Deposit(decimal amount)
    {
        balance += amount;
        transactions.Add($"Deposit {amount:F2}");
    }

    public void Withdraw(decimal amount)
    {
        if (amount <= balance)
        {
            balance -= amount;
            transactions.Add($"Withdraw {amount:F2}");
        }
    }

    public decimal Balance => balance;
    public int TransactionCount => transactions.Count;
}

class Program262_BankingTransactionSystem
{
    static void Main()
    {
        BankAccount262 account = new BankAccount262();
        account.Deposit(1000);
        account.Deposit(500);
        account.Withdraw(300);
        Console.WriteLine($"Balance = {account.Balance:F2}");
        Console.WriteLine($"Transactions = {account.TransactionCount}");
    }
}

