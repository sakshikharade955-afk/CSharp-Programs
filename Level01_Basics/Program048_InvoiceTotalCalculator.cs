/*
Program 048: Invoice Total Calculator
Level: Level 01 - Basics
Folder: Level01_Basics
File Name: Program048_InvoiceTotalCalculator.cs

Description: Calculates an invoice total from unit price, quantity, and discount percentage.

Sample Input:
125
4
10

Example Output:
Subtotal = 500.00
Discount = 50.00
Total = 450.00

Explanation: The subtotal is reduced by a percentage discount to produce the final total.
*/
using System;

class Program048_InvoiceTotalCalculator
{
    static void Main()
    {
        Console.Write("Enter unit price: ");
        double unitPrice = double.Parse(Console.ReadLine() ?? "0");
        Console.Write("Enter quantity: ");
        int quantity = int.Parse(Console.ReadLine() ?? "0");
        Console.Write("Enter discount percentage: ");
        double discountPercent = double.Parse(Console.ReadLine() ?? "0");

        double subtotal = unitPrice * quantity;
        double discount = subtotal * discountPercent / 100;
        Console.WriteLine($"Subtotal = {subtotal:F2}");
        Console.WriteLine($"Discount = {discount:F2}");
        Console.WriteLine($"Total = {subtotal - discount:F2}");
    }
}

