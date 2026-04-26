/*
Program 141: Exception Class Usage
Level: Level 03 - OOP
Folder: Level03_OOP
File Name: Program141_ExceptionClassUsage.cs

Description: Uses a custom exception class for invalid account withdrawal.

Sample Input:
1500

Example Output:
Error: Withdrawal exceeds account balance.

Explanation: Custom exceptions communicate domain-specific errors clearly.
*/
using System;

class InsufficientFundsException141 : Exception
{
    public InsufficientFundsException141(string message) : base(message)
    {
    }
}

class Account141
{
    private decimal balance = 1000;

    public void Withdraw(decimal amount)
    {
        if (amount > balance)
            throw new InsufficientFundsException141("Withdrawal exceeds account balance.");

        balance -= amount;
    }
}

class Program141_ExceptionClassUsage
{
    static void Main()
    {
        Account141 account = new Account141();
        Console.Write("Enter withdrawal amount: ");
        decimal amount = decimal.Parse(Console.ReadLine() ?? "0");

        try
        {
            account.Withdraw(amount);
            Console.WriteLine("Withdrawal successful.");
        }
        catch (InsufficientFundsException141 ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}

