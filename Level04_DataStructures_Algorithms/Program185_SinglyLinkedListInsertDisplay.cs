/*
Program 185: Singly Linked List Insert Display
Level: Level 04 - Data Structures & Algorithms
Folder: Level04_DataStructures_Algorithms
File Name: Program185_SinglyLinkedListInsertDisplay.cs

Description: Inserts nodes into a singly linked list and displays them.

Sample Input:
No input

Example Output:
Linked List: 10 20 30

Explanation: Each node stores data and a reference to the next node.
*/
using System;

class Node185
{
    public int Data;
    public Node185? Next;

    public Node185(int data)
    {
        Data = data;
    }
}

class SimpleLinkedList185
{
    private Node185? head;

    public void AddLast(int data)
    {
        Node185 node = new Node185(data);
        if (head == null)
        {
            head = node;
            return;
        }

        Node185 current = head;
        while (current.Next != null)
            current = current.Next;
        current.Next = node;
    }

    public void Display()
    {
        Node185? current = head;
        while (current != null)
        {
            Console.Write($"{current.Data} ");
            current = current.Next;
        }
        Console.WriteLine();
    }
}

class Program185_SinglyLinkedListInsertDisplay
{
    static void Main()
    {
        SimpleLinkedList185 list = new SimpleLinkedList185();
        list.AddLast(10);
        list.AddLast(20);
        list.AddLast(30);
        Console.Write("Linked List: ");
        list.Display();
    }
}

