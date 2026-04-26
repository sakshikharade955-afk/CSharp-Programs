/*
Program 276: API Retry Policy Demo
Level: Level 06 - Advanced Projects
Folder: Level06_AdvancedProjects
File Name: Program276_ApiRetryPolicyDemo.cs

Description: Simulates retrying a failing operation until it succeeds.

Sample Input:
No input

Example Output:
Attempt 1 failed.
Attempt 2 succeeded.

Explanation: Retry logic improves resilience when transient failures occur.
*/
using System;

class Program276_ApiRetryPolicyDemo
{
    static bool TryCall(int attempt) => attempt >= 2;

    static void Main()
    {
        for (int attempt = 1; attempt <= 3; attempt++)
        {
            if (TryCall(attempt))
            {
                Console.WriteLine($"Attempt {attempt} succeeded.");
                return;
            }

            Console.WriteLine($"Attempt {attempt} failed.");
        }
    }
}

