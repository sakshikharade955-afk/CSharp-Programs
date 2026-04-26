/*
Program 124: Value Object Money
Level: Level 03 - OOP
Folder: Level03_OOP
File Name: Program124_ValueObjectMoney.cs

Description: Creates a small Money value object with amount and currency.

Sample Input:
1500
INR

Example Output:
INR 1500.00

Explanation: A value object represents a concept using immutable data.
*/
using System;

class Money124
{
    public decimal Amount { get; }
    public string Currency { get; }

    public Money124(decimal amount, string currency)
    {
        Amount = amount;
        Currency = currency;
    }

    public override string ToString() => $"{Currency} {Amount:F2}";
}

class Program124_ValueObjectMoney
{
    static void Main()
    {
        Console.Write("Enter amount: ");
        decimal amount = decimal.Parse(Console.ReadLine() ?? "0");
        Console.Write("Enter currency code: ");
        string currency = Console.ReadLine() ?? "USD";
        Money124 money = new Money124(amount, currency);
        Console.WriteLine(money);
    }
}

