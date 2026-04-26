/*
Program 115: Abstract Payment Processor
Level: Level 03 - OOP
Folder: Level03_OOP
File Name: Program115_AbstractPaymentProcessor.cs

Description: Uses an abstract class to process card and wallet payments.

Sample Input:
1
250

Example Output:
Card payment processed: 250.00

Explanation: Abstract methods force derived classes to provide their own implementation.
*/
using System;

abstract class PaymentProcessor115
{
    public abstract void Process(decimal amount);
}

class CardPayment115 : PaymentProcessor115
{
    public override void Process(decimal amount)
    {
        Console.WriteLine($"Card payment processed: {amount:F2}");
    }
}

class WalletPayment115 : PaymentProcessor115
{
    public override void Process(decimal amount)
    {
        Console.WriteLine($"Wallet payment processed: {amount:F2}");
    }
}

class Program115_AbstractPaymentProcessor
{
    static void Main()
    {
        Console.Write("Choose payment type (1 Card, 2 Wallet): ");
        int choice = int.Parse(Console.ReadLine() ?? "1");
        Console.Write("Enter amount: ");
        decimal amount = decimal.Parse(Console.ReadLine() ?? "0");
        PaymentProcessor115 processor = choice == 2 ? new WalletPayment115() : new CardPayment115();
        processor.Process(amount);
    }
}

