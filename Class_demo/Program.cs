class Program
{
    static void Main()
    {
        Person p1 = new Person(1, "Vaish", "Hyderabad", "vaish@gmail.com", "9876543210");
        Person p2 = new Person(2, "arun", "karnataka", "arun@gmail.com", "9569842365");
        p1.Display();
        p2.Display();


        //string? data = p1.ToString();
        Console.WriteLine(p1.ToString());
        Console.WriteLine(p2.ToString());
    }
}