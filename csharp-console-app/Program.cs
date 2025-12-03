using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Welcome to the Greeting App!");
        Console.Write("Enter your name: ");
        
        string? name = Console.ReadLine();
        
        if (string.IsNullOrWhiteSpace(name))
        {
            name = "Friend";
        }
        
        GreetUser(name);
        ShowTimeOfDay();
    }
    
    static void GreetUser(string name)
    {
        Console.WriteLine($"\nHello, {name}! Nice to meet you!");
    }
    
    static void ShowTimeOfDay()
    {
        int hour = DateTime.Now.Hour;
        string timeGreeting = hour < 12 ? "Good morning!" : 
                              hour < 18 ? "Good afternoon!" : 
                              "Good evening!";
        
        Console.WriteLine($"{timeGreeting}");
        Console.WriteLine($"Current time: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
    }
}
