using System;
class Program
{
    static void Main()
    {
        string str = "as";
        object obj = str;
        if (str is int){
            Console.WriteLine("str is an integer");
        }
        else{
            Console.WriteLine("str is not an integer");
        }
        object[] MyObj = new object[3];
        MyObj[0] = 12;
        MyObj[1] = "ABC";
        MyObj[2] = true;
        string str2 = MyObj[0] as string;
        Console.WriteLine("str2 = {0}", str2);
        string str3 = MyObj[1] as string;
        Console.WriteLine("str3 = {0}", str3);
    }
}