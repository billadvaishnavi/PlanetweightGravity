using System;
using System.Text;
class Program
{   static void Main()
    {   // -------------------------
        // 1. String creation and operations
        // -------------------------
        char[] c = { 'e', 'd' };
        string str1 = new string(c);
        string str2 = "add";
        string str3 = String.Concat(str1, str2);
        Console.WriteLine("str3 = " + str3);
        string str4 = "Ganesh";
        string sub = str4.Substring(0, 5);
        Console.WriteLine("Substring: " + sub);
        string replaced = str4.Replace("esh", "apati");
        Console.WriteLine("Replaced string is {0}", replaced);
        // -------------------------
        // 2. String methods
        // -------------------------
        string text = "apple,banana,cherry";
        string[] fruits = text.Split(',');
        Console.WriteLine("\nAfter Split:");
        foreach (string fruit in fruits){
            Console.WriteLine(fruit);
        }
        string text2 = "Hello, World!";
        bool containsHello = text2.Contains("Hello");
        Console.WriteLine("\nContains Hello: " + containsHello);
        bool startsWithHello = text2.StartsWith("Hello");
        Console.WriteLine("StartsWith Hello: " + startsWithHello);
        bool endsWithWorld = text2.EndsWith("World!");
        Console.WriteLine("EndsWith World!: " + endsWithWorld);
        // -------------------------
        // 3. StringBuilder example
        // -------------------------
        StringBuilder sb = new StringBuilder();
        sb.Append("Hello");
        sb.Append(" World");
        Console.WriteLine("\nStringBuilder output: {0}", sb);
    }
}