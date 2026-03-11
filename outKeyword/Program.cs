using System;

class Program
{
    static void Main()
    {
        Console.Write("Enter Employee Name: ");
        string name = Console.ReadLine();

        Console.Write("Enter Salary: ");
        float salary = Convert.ToSingle(Console.ReadLine());

        float hra;
        float tax;
        string category;

        // Calling method with out params
        float salaryInHand = OutParamDemo(name, salary, out hra, out tax, out category);

        Console.WriteLine("\nEmployee Details");
        Console.WriteLine("Name: " + name);
        Console.WriteLine("Salary: " + salary);
        Console.WriteLine("HRA: " + hra);
        Console.WriteLine("Tax: " + tax);
        Console.WriteLine("Category: " + category);
        Console.WriteLine("Salary In Hand: " + salaryInHand);
    }

    public static float OutParamDemo(in string name, float salary, out float hra, out float tax, out string category)
    {
        if (salary > 0)
        {
            // Calculate HRA
            hra = salary * 0.1f; // 10% of salary

            // Calculate tax
            if (salary >= 50000)
            {
                tax = salary * 0.2f;
                category = "Manager";

                // Deduct hra and tax
                return (salary - hra - tax);
            }

            tax = salary * 0.1f;
            category = "Staff";

            // Deduct hra and tax
            return (salary - hra - tax);
        }

        hra = 0;
        tax = 0;
        category = "Invalid data";

        return salary;
    }
}