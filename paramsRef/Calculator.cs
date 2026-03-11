using System;

public class Calculator
{
    // Method1-using ref
    public void AddBonus(ref int number)
    {
        number = number + 10;
    }

    // Method2-using params
    public int Sum(params int[] numbers)
    {
        int total = 0;
        foreach (int n in numbers)
        {
            total += n;
        }
        return total;
    }
    // Method 3
    public void DisplayNumber(int num)
    {
        Console.WriteLine("Number after ref modification: " + num);
    }
    // Method 4
    public void ShowSum(int result)
    {
        Console.WriteLine("Sum using params: " + result);
    }
}
