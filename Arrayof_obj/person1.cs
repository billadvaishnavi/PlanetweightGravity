using System;

class Person
{
    public string Name;
    public string Gender;
    public int Age;

    public void ReadData()
    {
        Console.Write("Enter Name: ");
        Name = Console.ReadLine();

        Console.Write("Enter Gender: ");
        Gender = Console.ReadLine();

        Console.Write("Enter Age: ");
        Age = Convert.ToInt32(Console.ReadLine());
    }

    public void DisplayData()
    {
        Console.WriteLine("Name   : " + Name);
        Console.WriteLine("Gender : " + Gender);
        Console.WriteLine("Age    : " + Age);
    }
}