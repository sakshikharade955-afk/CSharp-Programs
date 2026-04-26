/*
Program 187: Binary Tree Inorder Traversal
Level: Level 04 - Data Structures & Algorithms
Folder: Level04_DataStructures_Algorithms
File Name: Program187_BinaryTreeInorderTraversal.cs

Description: Performs inorder traversal of a binary tree.

Sample Input:
No input

Example Output:
Inorder: 2 4 5 7 9

Explanation: Inorder traversal visits left subtree, root, then right subtree.
*/
using System;

class TreeNode187
{
    public int Data;
    public TreeNode187? Left;
    public TreeNode187? Right;

    public TreeNode187(int data)
    {
        Data = data;
    }
}

class Program187_BinaryTreeInorderTraversal
{
    static void Inorder(TreeNode187? node)
    {
        if (node == null)
            return;

        Inorder(node.Left);
        Console.Write($"{node.Data} ");
        Inorder(node.Right);
    }

    static void Main()
    {
        TreeNode187 root = new TreeNode187(5)
        {
            Left = new TreeNode187(4) { Left = new TreeNode187(2) },
            Right = new TreeNode187(9) { Left = new TreeNode187(7) }
        };

        Console.Write("Inorder: ");
        Inorder(root);
        Console.WriteLine();
    }
}

