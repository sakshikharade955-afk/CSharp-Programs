/*
Program 263: Ticket Booking System
Level: Level 06 - Advanced Projects
Folder: Level06_AdvancedProjects
File Name: Program263_TicketBookingSystem.cs

Description: Books tickets while checking seat availability.

Sample Input:
No input

Example Output:
Booked 3 ticket(s).
Remaining Seats = 7

Explanation: The booking method updates available seats only when enough seats remain.
*/
using System;

class EventTicket263
{
    public int AvailableSeats { get; private set; }

    public EventTicket263(int seats)
    {
        AvailableSeats = seats;
    }

    public bool Book(int count)
    {
        if (count > AvailableSeats)
            return false;

        AvailableSeats -= count;
        return true;
    }
}

class Program263_TicketBookingSystem
{
    static void Main()
    {
        EventTicket263 ticket = new EventTicket263(10);
        Console.WriteLine(ticket.Book(3) ? "Booked 3 ticket(s)." : "Booking failed.");
        Console.WriteLine($"Remaining Seats = {ticket.AvailableSeats}");
    }
}

