//using System;
//class Program
//{   static void Main()
//    {
//        int? i = 10;
//        int j;
//        j = (int)i;
//        Console.WriteLine("j = " + j);
//        i = j * 2;
//        Console.WriteLine("i = " + i);
//        int k;
//        k = i ?? 10;
//        Console.WriteLine("k = " + k);
//        Console.ReadLine();
//    }
//}
//TERNARY OPERATOR example

using System;
class Program
{   static void Main()
    {
        int a = 10;
        int b = 20;
        int max = (a > b) ? a : b;
        Console.WriteLine("Maximum number = " + max);
    }
}