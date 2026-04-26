/*
Program 103: Bank Account Encapsulation
Level: Level 03 - OOP
Folder: Level03_OOP
File Name: Program103_BankAccountEncapsulation.cs

Description: Demonstrates encapsulation with deposit and withdrawal methods.

Sample Input:
500
200

Example Output:
Balance = 1300.00

Explanation: The balance field is private, so it can only be changed through controlled methods.
*/
using System;

class BankAccount103
{
    private decimal balance = 1000;

    public void Deposit(decimal amount)
    {
        if (amount > 0)
            balance += amount;
    }

    public void Withdraw(decimal amount)
    {
        if (amount > 0 && amount <= balance)
            balance -= amount;
    }

    public decimal GetBalance()
    {
        return balance;
    }
}

class Program103_BankAccountEncapsulation
{
    static void Main()
    {
        BankAccount103 account = new BankAccount103();
        Console.Write("Enter deposit amount: ");
        account.Deposit(decimal.Parse(Console.ReadLine() ?? "0"));
        Console.Write("Enter withdrawal amount: ");
        account.Withdraw(decimal.Parse(Console.ReadLine() ?? "0"));
        Console.WriteLine($"Balance = {account.GetBalance():F2}");
    }
}

