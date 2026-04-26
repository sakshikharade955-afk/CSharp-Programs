/*
Program 270: File Encryption Demo
Level: Level 06 - Advanced Projects
Folder: Level06_AdvancedProjects
File Name: Program270_FileEncryptionDemo.cs

Description: Demonstrates a simple XOR-based file encryption and decryption workflow.

Sample Input:
No input

Example Output:
Decrypted Text = Secret Message

Explanation: XOR with the same key can both encrypt and decrypt bytes for demonstration purposes.
*/
using System;
using System.IO;
using System.Text;

class Program270_FileEncryptionDemo
{
    static byte[] Transform(byte[] data, byte key)
    {
        byte[] result = new byte[data.Length];
        for (int i = 0; i < data.Length; i++)
            result[i] = (byte)(data[i] ^ key);
        return result;
    }

    static void Main()
    {
        byte key = 42;
        byte[] plain = Encoding.UTF8.GetBytes("Secret Message");
        byte[] encrypted = Transform(plain, key);
        File.WriteAllBytes("secret.bin", encrypted);

        byte[] decrypted = Transform(File.ReadAllBytes("secret.bin"), key);
        Console.WriteLine($"Decrypted Text = {Encoding.UTF8.GetString(decrypted)}");
    }
}

