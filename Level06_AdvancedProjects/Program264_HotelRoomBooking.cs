/*
Program 264: Hotel Room Booking
Level: Level 06 - Advanced Projects
Folder: Level06_AdvancedProjects
File Name: Program264_HotelRoomBooking.cs

Description: Finds and books the first available hotel room.

Sample Input:
No input

Example Output:
Booked Room = 101

Explanation: A room list is searched for availability, then the selected room is marked unavailable.
*/
using System;
using System.Collections.Generic;
using System.Linq;

class Room264
{
    public int Number { get; set; }
    public bool IsAvailable { get; set; }
}

class Program264_HotelRoomBooking
{
    static void Main()
    {
        List<Room264> rooms = new List<Room264>
        {
            new Room264 { Number = 101, IsAvailable = true },
            new Room264 { Number = 102, IsAvailable = false }
        };

        Room264? room = rooms.FirstOrDefault(item => item.IsAvailable);
        if (room != null)
        {
            room.IsAvailable = false;
            Console.WriteLine($"Booked Room = {room.Number}");
        }
    }
}

