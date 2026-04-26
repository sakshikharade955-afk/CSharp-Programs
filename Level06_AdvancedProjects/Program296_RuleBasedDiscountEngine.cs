/*
Program 296: Rule Based Discount Engine
Level: Level 06 - Advanced Projects
Folder: Level06_AdvancedProjects
File Name: Program296_RuleBasedDiscountEngine.cs

Description: Applies discount rules to an order total.

Sample Input:
No input

Example Output:
Final Total = 900.00

Explanation: Business rules are represented as conditions that modify the final price.
*/
using System;

class Program296_RuleBasedDiscountEngine
{
    static void Main()
    {
        decimal total = 1000;
        bool isPremiumCustomer = true;

        if (total >= 500)
            total -= total * 0.05m;
        if (isPremiumCustomer)
            total -= total * 0.05m;

        Console.WriteLine($"Final Total = {total:F2}");
    }
}

