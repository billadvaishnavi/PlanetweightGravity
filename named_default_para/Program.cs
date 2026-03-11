using System;

class PizzaParlor
{
    static void PlaceOrder(
        string customerName, 
        string size = "Small", 
        string topping = "Cheese", 
        bool extraSauce = false
        )
    {
        Console.WriteLine($"Order for {customerName}: A {size} pizza with {topping}. (Extra Sauce: {extraSauce})");
    }

    static void Main()
    {
        PlaceOrder("Alice");

        PlaceOrder("Bob", "Large");

        PlaceOrder("Charlie", topping: "Pepperoni");

        PlaceOrder(extraSauce: true, topping: "Mushrooms", size: "Medium", customerName: "Dan");
    }
}