/*
Program 184: Tower of Hanoi
Level: Level 04 - Data Structures & Algorithms
Folder: Level04_DataStructures_Algorithms
File Name: Program184_TowerOfHanoi.cs

Description: Prints the moves required to solve Tower of Hanoi.

Sample Input:
3

Example Output:
Move disk 1 from A to C
Move disk 2 from A to B
...

Explanation: The recursive solution moves n-1 disks, moves the largest disk, then moves n-1 disks again.
*/
using System;

class Program184_TowerOfHanoi
{
    static void Solve(int disks, char source, char auxiliary, char destination)
    {
        if (disks == 0)
            return;

        Solve(disks - 1, source, destination, auxiliary);
        Console.WriteLine($"Move disk {disks} from {source} to {destination}");
        Solve(disks - 1, auxiliary, source, destination);
    }

    static void Main()
    {
        Console.Write("Enter number of disks: ");
        int disks = int.Parse(Console.ReadLine() ?? "0");
        Solve(disks, 'A', 'B', 'C');
    }
}

