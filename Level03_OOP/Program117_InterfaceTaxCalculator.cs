/*
Program 117: Interface Tax Calculator
Level: Level 03 - OOP
Folder: Level03_OOP
File Name: Program117_InterfaceTaxCalculator.cs

Description: Calculates tax using an interface-based service.

Sample Input:
1000

Example Output:
Tax = 180.00

Explanation: The tax calculator class implements a shared calculation contract.
*/
using System;

interface ITaxCalculator117
{
    decimal CalculateTax(decimal amount);
}

class GstTaxCalculator117 : ITaxCalculator117
{
    public decimal CalculateTax(decimal amount)
    {
        return amount * 0.18m;
    }
}

class Program117_InterfaceTaxCalculator
{
    static void Main()
    {
        Console.Write("Enter taxable amount: ");
        decimal amount = decimal.Parse(Console.ReadLine() ?? "0");
        ITaxCalculator117 calculator = new GstTaxCalculator117();
        Console.WriteLine($"Tax = {calculator.CalculateTax(amount):F2}");
    }
}

