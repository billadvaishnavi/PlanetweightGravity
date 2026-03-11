using System;

class Program
{
    static void Main()
    {
        Console.Write("Enter your weight in kg: ");
        double weight = Convert.ToDouble(Console.ReadLine());

        Console.Write("Enter your height in m: ");
        double height = Convert.ToDouble(Console.ReadLine());

        double bmi = weight / (height * height);

        Console.WriteLine("Your BMI is: " + bmi);
    }
}