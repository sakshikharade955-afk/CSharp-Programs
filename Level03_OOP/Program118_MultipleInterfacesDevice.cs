/*
Program 118: Multiple Interfaces Device
Level: Level 03 - OOP
Folder: Level03_OOP
File Name: Program118_MultipleInterfacesDevice.cs

Description: Demonstrates a class implementing multiple interfaces.

Sample Input:
No input

Example Output:
Device powered on.
Device connected to network.

Explanation: A class can implement more than one interface to combine capabilities.
*/
using System;

interface IPowerable118
{
    void PowerOn();
}

interface IConnectable118
{
    void Connect();
}

class SmartDevice118 : IPowerable118, IConnectable118
{
    public void PowerOn()
    {
        Console.WriteLine("Device powered on.");
    }

    public void Connect()
    {
        Console.WriteLine("Device connected to network.");
    }
}

class Program118_MultipleInterfacesDevice
{
    static void Main()
    {
        SmartDevice118 device = new SmartDevice118();
        device.PowerOn();
        device.Connect();
    }
}

