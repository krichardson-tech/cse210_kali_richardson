using System;

class Program
{
    static void Main(string[] args)
    {
    // creating the addresses
        Address address1 = new Address("742 Evergreen Terrace", "Rexburg", "Idaho", "USA");
        Address address2 = new Address("18 Maple Crescent", "Toronto", "Ontario", "Canada");

    // creating the customers
        Customer customer1 = new Customer("Sierra Blackwood", address1);
        Customer customer2 = new Customer("Hannah Becker", address2);

        //customer 1
        Product product1 = new Product("Flamin' Hot Cheetos", 101, 4.99, 2);
        Product product2 = new Product("Frozen Pepperoni Pizza", 102, 7.49, 1);
        Product product3 = new Product("Canned Olives", 103, 2.99, 1);
        //customer 2
        Product product4 = new Product("Maple Syrup", 104, 6.99, 2);
        Product product5 = new Product("Caramel Bites", 105, 3.49, 1);


    // making lists for each order that holds all the products
        List<Product> order1products = new List<Product>();
        order1products.Add(product1);
        order1products.Add(product2);
        order1products.Add(product3);
        List<Product> order2products = new List<Product>();
        order2products.Add(product4);
        order2products.Add(product5);

    // creating the orders
        Order order1 = new Order(order1products, customer1);
        Order order2 = new Order(order2products, customer2);

    // display
        Console.WriteLine("~~~");
        Console.WriteLine($"Shipping Label: {order1.ShippingLabel()}  \n- Total Price: ${order1.TotalPrice()} - \nPacking Label: \n{order1.PackingLabel()}");
        Console.WriteLine($"Shipping Label: {order2.ShippingLabel()}  \n- Total Price: ${order2.TotalPrice()} - \nPacking Label: \n{order2.PackingLabel()}");
        Console.WriteLine("~~~");

    }
}