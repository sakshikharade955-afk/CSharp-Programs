/*
Program 275: REST API Consumer With Model
Level: Level 06 - Advanced Projects
Folder: Level06_AdvancedProjects
File Name: Program275_RESTAPIConsumerWithModel.cs

Description: Fetches JSON from a REST API and deserializes it into a model.

Sample Input:
No input

Example Output:
Post 1: sunt aut facere repellat provident occaecati excepturi optio reprehenderit

Explanation: HttpClient retrieves JSON and System.Text.Json maps it to a C# object.
*/
using System;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

class Post275
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
}

class Program275_RESTAPIConsumerWithModel
{
    static async Task Main()
    {
        using HttpClient client = new HttpClient();
        string json = await client.GetStringAsync("https://jsonplaceholder.typicode.com/posts/1");
        Post275? post = JsonSerializer.Deserialize<Post275>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        Console.WriteLine(post == null ? "No post returned." : $"Post {post.Id}: {post.Title}");
    }
}

