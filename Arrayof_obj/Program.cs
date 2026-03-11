using System;
class Program
{
    static void Main()
    {
        Person[] people = new Person[5];  
        for (int i = 0; i < 5; i++)
        {
            people[i] = new Person();  
            Console.WriteLine("\nEnter Details of Person " + (i + 1));
            people[i].ReadData();       
        }
        Console.WriteLine("\nPerson Details\n");

        for (int i = 0; i < 5; i++)
        {
            people[i].DisplayData();  
        }
    }
}