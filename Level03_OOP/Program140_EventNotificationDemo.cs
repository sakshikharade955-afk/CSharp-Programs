/*
Program 140: Event Notification Demo
Level: Level 03 - OOP
Folder: Level03_OOP
File Name: Program140_EventNotificationDemo.cs

Description: Raises an event when a download is completed.

Sample Input:
No input

Example Output:
Download completed event received.

Explanation: Events let an object notify subscribers when something important happens.
*/
using System;

class Downloader140
{
    public event Action? DownloadCompleted;

    public void CompleteDownload()
    {
        DownloadCompleted?.Invoke();
    }
}

class Program140_EventNotificationDemo
{
    static void Main()
    {
        Downloader140 downloader = new Downloader140();
        downloader.DownloadCompleted += () => Console.WriteLine("Download completed event received.");
        downloader.CompleteDownload();
    }
}

