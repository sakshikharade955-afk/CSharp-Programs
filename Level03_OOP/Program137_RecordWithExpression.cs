/*
Program 137: Record With Expression
Level: Level 03 - OOP
Folder: Level03_OOP
File Name: Program137_RecordWithExpression.cs

Description: Creates a modified copy of a record using a with expression.

Sample Input:
No input

Example Output:
Original: Basic Plan - 499
Updated: Premium Plan - 499

Explanation: A with expression copies a record while changing selected properties.
*/
using System;

record Subscription137(string PlanName, decimal Price);

class Program137_RecordWithExpression
{
    static void Main()
    {
        Subscription137 original = new Subscription137("Basic Plan", 499);
        Subscription137 updated = original with { PlanName = "Premium Plan" };
        Console.WriteLine($"Original: {original.PlanName} - {original.Price}");
        Console.WriteLine($"Updated: {updated.PlanName} - {updated.Price}");
    }
}

