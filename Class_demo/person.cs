using System;

class Person
{
    int id;
    string name { get; set; }
    string address { get; set; }
    string email { get; set; }
    string phoneNumber { get; set; }
    public Person(int id, string name, string address, string email, string phoneNumber)
    {
        this.id = id;
        this.name = name;
        this.address = address;
        this.email = email;
        this.phoneNumber = phoneNumber;
    }
    public override string ToString()
    {
        return $"id : {this.id}, name: { name},Address :{address}, Email: { email}, phoneNo: { phoneNumber }";
    }
    public void Display() { 
        Console.WriteLine($"id : {this.id}, name: {name},Address :{address}, Email: {email}, phoneNo: {phoneNumber}"); 
    }
}

