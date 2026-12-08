using app.Models;
namespace app.Data;

public static class SeedData
{
    public static void Seed()
    {
        DataStore.Products.Add(new Product("Tipkovnica K1", Category.Periferija, 49.99m, 12));
        DataStore.Products.Add(new Product("Mis M3", Category.Periferija, 24.99m, 30));
        DataStore.Products.Add(new Product("Monitor 27", Category.Elektronika, 229.00m, 5));
        DataStore.Products.Add(new Product("Slusalice H2", Category.Elektronika, 59.90m, 8));
        DataStore.Products.Add(new Product("Antivirus 1god", Category.Software, 29.99m, 100));
        DataStore.Products.Add(new Product("Podloga za mis", Category.Ostalo, 9.99m, 40));
        DataStore.Customers.Add(new Customer("Ana", "Anic"));
        DataStore.Customers.Add(new Customer("Marko", "Maric"));
        DataStore.Customers.Add(new Customer("Ivana", "Ivic"));

        var order1 = new Order(DataStore.Customers[0], new List<OrderItem>
        {
            new OrderItem(DataStore.Products[0], 1),
            new OrderItem(DataStore.Products[1], 2),
            new OrderItem(DataStore.Products[5], 3)
        });

        var order2 = new Order(DataStore.Customers[1], new List<OrderItem>
        {
            new OrderItem(DataStore.Products[2], 1)
        });
        order2.Status = OrderStatus.Poslano;

        var order3 = new Order(DataStore.Customers[2], new List<OrderItem>
        {
            new OrderItem(DataStore.Products[3], 1),
            new OrderItem(DataStore.Products[4], 2)
        });
        order3.Status = OrderStatus.Dostavljeno;

        DataStore.Orders.Add(order1);
        DataStore.Orders.Add(order2);
        DataStore.Orders.Add(order3);
    }
}