using System;

class Program
{
    static void Main(string[] args)
    {
        // Order 1: USA customer
        Address address1 = new Address("123 Main St", "Rexburg", "ID", "USA");
        Customer customer1 = new Customer("Alice Johnson", address1);
        Order order1 = new Order(customer1);
        order1.AddProduct(new Product("Notebook", "N100", 3.00, 5));
        order1.AddProduct(new Product("Pen Pack", "P200", 4.50, 2));
        order1.AddProduct(new Product("Backpack", "B300", 25.00, 1));

        // Order 2: international customer
        Address address2 = new Address("45 Queen Street", "Toronto", "ON", "Canada");
        Customer customer2 = new Customer("Liam Smith", address2);
        Order order2 = new Order(customer2);
        order2.AddProduct(new Product("Desk Lamp", "L400", 18.75, 2));
        order2.AddProduct(new Product("USB Cable", "U500", 6.00, 3));

        DisplayOrder(order1);
        DisplayOrder(order2);
    }

    static void DisplayOrder(Order order)
    {
        Console.WriteLine(order.GetPackingLabel());
        Console.WriteLine(order.GetShippingLabel());
        Console.WriteLine($"Total Price: ${order.GetTotalCost():F2}");
        Console.WriteLine("----------------------------------------\n");
    }
}