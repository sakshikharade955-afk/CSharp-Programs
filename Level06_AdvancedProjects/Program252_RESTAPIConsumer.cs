/*
Program 252: REST API Consumer
Level: Level 06 - Advanced Projects
Folder: Level06_AdvancedProjects
File Name: Program252_RESTAPIConsumer.cs

Description: Consumes a REST API endpoint using HttpClient and prints a short response preview.

Sample Input:
No input

Example Output:
Status: OK
Preview: { "userId": 1, ...

Explanation: HttpClient sends an HTTP GET request asynchronously and reads the response body as text.
*/
using System;
using System.Net.Http;
using System.Threading.Tasks;

class Program252_RESTAPIConsumer
{
    static async Task Main()
    {
        using HttpClient client = new HttpClient();
        HttpResponseMessage response = await client.GetAsync("https://jsonplaceholder.typicode.com/posts/1");
        string body = await response.Content.ReadAsStringAsync();
        string preview = body.Length > 60 ? body.Substring(0, 60).Replace(Environment.NewLine, " ") + "..." : body;

        Console.WriteLine($"Status: {response.StatusCode}");
        Console.WriteLine($"Preview: {preview}");
    }
}

