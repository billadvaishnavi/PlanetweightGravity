using System;

class BMI
{
    double height;
    double weight;
    public BMI()
    {
        height = 0;
        weight = 0;
    }
    public BMI(double h, double w)
    {
        height = h;
        weight = w;
    }

    public void CalculateBMI()
    {
        double bmi = weight / (height * height);
        Console.WriteLine("BMI Value: " + bmi);
    }
}
class Program
{
    static void Main()
    {
        BMI b1 = new BMI();          // Default constructor
        BMI b2 = new BMI(1.7, 65);   // Parameterized constructor

        b1.CalculateBMI();
        b2.CalculateBMI();
    }
}