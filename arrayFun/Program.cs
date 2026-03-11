using System;
namespace arrayFun;

class Program
{
    static void Main()
    {
        double[] fees = new double[5];
        for (int i = 0; i < fees.Length; i++)
        {
            while (true)
            {
                Console.Write($"Enter fees for Student {i + 1}: ");
                double input = Convert.ToDouble(Console.ReadLine());
                if (input < 5000 || input > 10000)
                {
                    Console.WriteLine("Fees should be between 5000 and 10000.");
                }
                else
                {
                    fees[i] = input;
                    break;
                }
            }
        }
        double[] updatedFees = CalculateDiscount(fees);

        Console.WriteLine("\nFees After Discount:");

        for (int i = 0; i < updatedFees.Length; i++)
        {
            Console.WriteLine($"Student {i + 1} Fees: {updatedFees[i]}");
        }
    }
    static double[] CalculateDiscount(double[] fees)
    {
        double[] newFees = new double[fees.Length];

        for (int i = 0; i < fees.Length; i++)
        {
            if (fees[i] > 7000)
            {
                double discount = fees[i] * 0.05;
                newFees[i] = fees[i] - discount;
            }
            else
            {
                newFees[i] = fees[i];
            }
        }

        return newFees;
    }
}