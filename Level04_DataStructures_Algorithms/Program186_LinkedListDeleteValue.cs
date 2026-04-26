/*
Program 186: Linked List Delete Value
Level: Level 04 - Data Structures & Algorithms
Folder: Level04_DataStructures_Algorithms
File Name: Program186_LinkedListDeleteValue.cs

Description: Deletes a value from a singly linked list.

Sample Input:
20

Example Output:
After Delete: 10 30

Explanation: The algorithm relinks nodes so the matching node is skipped.
*/
using System;

class Node186
{
    public int Data;
    public Node186? Next;

    public Node186(int data)
    {
        Data = data;
    }
}

class SimpleLinkedList186
{
    private Node186? head;

    public void AddLast(int data)
    {
        if (head == null)
        {
            head = new Node186(data);
            return;
        }

        Node186 current = head;
        while (current.Next != null)
            current = current.Next;
        current.Next = new Node186(data);
    }

    public void Delete(int data)
    {
        if (head == null)
            return;
        if (head.Data == data)
        {
            head = head.Next;
            return;
        }

        Node186 current = head;
        while (current.Next != null && current.Next.Data != data)
            current = current.Next;
        if (current.Next != null)
            current.Next = current.Next.Next;
    }

    public void Display()
    {
        Node186? current = head;
        while (current != null)
        {
            Console.Write($"{current.Data} ");
            current = current.Next;
        }
        Console.WriteLine();
    }
}

class Program186_LinkedListDeleteValue
{
    static void Main()
    {
        SimpleLinkedList186 list = new SimpleLinkedList186();
        list.AddLast(10);
        list.AddLast(20);
        list.AddLast(30);
        Console.Write("Enter value to delete: ");
        int value = int.Parse(Console.ReadLine() ?? "0");
        list.Delete(value);
        Console.Write("After Delete: ");
        list.Display();
    }
}

