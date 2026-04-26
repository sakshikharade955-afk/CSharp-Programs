/*
Program 188: Binary Search Tree Insert Search
Level: Level 04 - Data Structures & Algorithms
Folder: Level04_DataStructures_Algorithms
File Name: Program188_BinarySearchTreeInsertSearch.cs

Description: Inserts values into a binary search tree and searches for a target.

Sample Input:
7

Example Output:
Found: True

Explanation: In a binary search tree, smaller values go left and larger values go right.
*/
using System;

class BstNode188
{
    public int Data;
    public BstNode188? Left;
    public BstNode188? Right;

    public BstNode188(int data)
    {
        Data = data;
    }
}

class BinarySearchTree188
{
    private BstNode188? root;

    public void Insert(int value)
    {
        root = Insert(root, value);
    }

    private BstNode188 Insert(BstNode188? node, int value)
    {
        if (node == null)
            return new BstNode188(value);

        if (value < node.Data)
            node.Left = Insert(node.Left, value);
        else if (value > node.Data)
            node.Right = Insert(node.Right, value);

        return node;
    }

    public bool Contains(int value)
    {
        BstNode188? current = root;
        while (current != null)
        {
            if (current.Data == value)
                return true;
            current = value < current.Data ? current.Left : current.Right;
        }

        return false;
    }
}

class Program188_BinarySearchTreeInsertSearch
{
    static void Main()
    {
        BinarySearchTree188 tree = new BinarySearchTree188();
        foreach (int value in new[] { 5, 3, 8, 2, 4, 7, 9 })
            tree.Insert(value);

        Console.Write("Enter value to search: ");
        int target = int.Parse(Console.ReadLine() ?? "0");
        Console.WriteLine($"Found: {tree.Contains(target)}");
    }
}

