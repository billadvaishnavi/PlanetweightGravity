using System;

class Program
{
    static void Main()
    {
        Environment.SetEnvironmentVariable("Greeting", "Good Afternoon", EnvironmentVariableTarget.Machine);
        string? greeting = Environment.GetEnvironmentVariable("Greeting", EnvironmentVariableTarget.Machine);

        Environment.SetEnvironmentVariable("SQLConn", "SQLConn",       EnvironmentVariableTarget.Machine);
        string? sqlConn = Environment.GetEnvironmentVariable("SQLConn", EnvironmentVariableTarget.Machine);

        Console.WriteLine("Greeting: " + greeting);
        Console.WriteLine("SQL Connection: " + sqlConn);
    }
}