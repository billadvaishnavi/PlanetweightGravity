using System;

class BMI
{
    double height;
    double weight;
    public BMI()
    {
        Console.WriteLine("BMI Calculator");
    }
    public BMI(double h) : this()
    {
        height = h;
    }
    public BMI(double h, double w) : this(h)
    {
        weight = w;
    }

    public void CalculateBMI()
    {
        double bmi = weight / (height * height);

        object boxed = bmi;
        Console.WriteLine("Boxed BMI Value: " + boxed);

        double unboxed = (double)boxed;
        Console.WriteLine("Unboxed BMI Value: " + unboxed);
    }
}
class Program
{
    static void Main()
    {
        Console.Write("Enter height in m: ");
        double height = Convert.ToDouble(Console.ReadLine());

        Console.Write("Enter weight in kg: ");
        double weight = Convert.ToDouble(Console.ReadLine());

        BMI obj = new BMI(height, weight);

        obj.CalculateBMI();
    }
}