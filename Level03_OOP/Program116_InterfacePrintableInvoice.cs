/*
Program 116: Interface Printable Invoice
Level: Level 03 - OOP
Folder: Level03_OOP
File Name: Program116_InterfacePrintableInvoice.cs

Description: Implements an interface for printable invoice output.

Sample Input:
INV-101
799

Example Output:
Invoice INV-101 Total: 799.00

Explanation: An interface defines a contract that the Invoice class must implement.
*/
using System;

interface IPrintable116
{
    void Print();
}

class Invoice116 : IPrintable116
{
    public string InvoiceNumber { get; set; } = string.Empty;
    public decimal Total { get; set; }

    public void Print()
    {
        Console.WriteLine($"Invoice {InvoiceNumber} Total: {Total:F2}");
    }
}

class Program116_InterfacePrintableInvoice
{
    static void Main()
    {
        Invoice116 invoice = new Invoice116();
        Console.Write("Enter invoice number: ");
        invoice.InvoiceNumber = Console.ReadLine() ?? string.Empty;
        Console.Write("Enter total: ");
        invoice.Total = decimal.Parse(Console.ReadLine() ?? "0");
        invoice.Print();
    }
}

