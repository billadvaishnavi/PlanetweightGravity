using System;
class Person
{   public string Name;
    public int Age;

    static Person(){
        Console.WriteLine("Static Constructor Called");
    }

    public Person(string name, int age){
        Name = name;
        Age = age;
    }

    public Person(Person p){
        Name = p.Name;
        Age = p.Age;
    }

    public void Display(){
        Console.WriteLine("Name: " + Name);
        Console.WriteLine("Age: " + Age);
    }
}

