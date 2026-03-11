class Program
{
    static void Main()
    {
        Person p1 = new Person("Ram", 25);

        Person p2 = new Person(p1);

        p1.Display();
        p2.Display();
    }
}
//p1 object created
//      ↓
//p1 passed to copy constructor
//      ↓
//values copied
//      ↓
//new object p2 created