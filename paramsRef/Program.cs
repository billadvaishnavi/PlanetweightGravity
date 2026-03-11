using System;

class Program
{
    static void Main()
    {
        Calculator calc = new Calculator();
        int value = 20;
        calc.AddBonus(ref value);   //Calling ref method
        
        calc.DisplayNumber(value);  //Display result
        
        int result = calc.Sum(5, 10, 15, 20);   //Calling params method

        calc.ShowSum(result);
    }
}