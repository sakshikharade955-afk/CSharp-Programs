/*
Program 139: Operator Overload Complex
Level: Level 03 - OOP
Folder: Level03_OOP
File Name: Program139_OperatorOverloadComplex.cs

Description: Overloads the plus operator for a simple complex number class.

Sample Input:
No input

Example Output:
Sum = 6 + 8i

Explanation: Operator overloading lets user-defined types support natural arithmetic syntax.
*/
using System;

class Complex139
{
    public int Real { get; }
    public int Imaginary { get; }

    public Complex139(int real, int imaginary)
    {
        Real = real;
        Imaginary = imaginary;
    }

    public static Complex139 operator +(Complex139 left, Complex139 right)
    {
        return new Complex139(left.Real + right.Real, left.Imaginary + right.Imaginary);
    }
}

class Program139_OperatorOverloadComplex
{
    static void Main()
    {
        Complex139 first = new Complex139(2, 3);
        Complex139 second = new Complex139(4, 5);
        Complex139 sum = first + second;
        Console.WriteLine($"Sum = {sum.Real} + {sum.Imaginary}i");
    }
}

