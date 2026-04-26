/*
Program 096: Simple ATM Menu
Level: Level 02 - Control Flow & Methods
Folder: Level02_ControlFlow_Methods
File Name: Program096_SimpleAtmMenu.cs

Description: Simulates a simple ATM balance, deposit, and withdrawal menu.

Sample Input:
2
250

Example Output:
Updated Balance = 1250.00

Explanation: Menu choices use branching to update or display the account balance.
*/
using System;

class Program096_SimpleAtmMenu
{
    static void Main()
    {
        double balance = 1000;
        Console.WriteLine("1. Check Balance  2. Deposit  3. Withdraw");
        Console.Write("Choose option: ");
        int choice = int.Parse(Console.ReadLine() ?? "0");

        if (choice == 1)
        {
            Console.WriteLine($"Balance = {balance:F2}");
        }
        else if (choice == 2)
        {
            Console.Write("Enter deposit amount: ");
            double amount = double.Parse(Console.ReadLine() ?? "0");
            balance += amount;
            Console.WriteLine($"Updated Balance = {balance:F2}");
        }
        else if (choice == 3)
        {
            Console.Write("Enter withdrawal amount: ");
            double amount = double.Parse(Console.ReadLine() ?? "0");
            if (amount <= balance)
                balance -= amount;
            else
                Console.WriteLine("Insufficient funds.");

            Console.WriteLine($"Updated Balance = {balance:F2}");
        }
        else
        {
            Console.WriteLine("Invalid option.");
        }
    }
}

