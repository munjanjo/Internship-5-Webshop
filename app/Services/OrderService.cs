using app.Data;
using app.Models;
namespace app.Services;

public static class OrderService
{
    public static void PrintAllOrders()
    {
        foreach (var order in DataStore.Orders)
        {
            Console.WriteLine(order);
        }
        Console.WriteLine("Pritisni bilo koju tipku...");
        Console.ReadKey();
    }
    public static void AddNewOrder()
    {
        for (int i = 0; i < DataStore.Customers.Count; i++)
        {
            System.Console.WriteLine($"{i + 1}) {DataStore.Customers[i].FirstName} {DataStore.Customers[i].LastName}");
        }
        int choice;
        while (true)
        {
            System.Console.Write("Unesi redni broj korisnika: ");
            int.TryParse(Console.ReadLine(), out choice);
            if (choice > 0 && choice <= DataStore.Customers.Count)
                break;
            else
            {
                System.Console.WriteLine("Pogresan unos!");
            }
        }
        Customer customer = DataStore.Customers[choice - 1];
        bool isRunning = true;
        List<OrderItem> orderItems = new List<OrderItem>();
        while (isRunning)
        {
            for (int i = 0; i < DataStore.Products.Count; i++)
            {
                var p = DataStore.Products[i];
                int available = p.StockQuantity - orderItems.Where(x => x.Product == p).Sum(x => x.Quantity);
                System.Console.WriteLine($"{i + 1}) {p.Name} | {p.Category} | {p.Price} EUR | na stanju: {available}");
            }
            while (true)
            {
                System.Console.Write("Unesi redni broj proizvoda: ");
                int.TryParse(Console.ReadLine(), out choice);
                if (choice > 0 && choice <= DataStore.Products.Count)
                {
                    Product testProduct = DataStore.Products[choice - 1];
                    int testAvailable = testProduct.StockQuantity - orderItems.Where(x => x.Product == testProduct).Sum(x => x.Quantity);
                    if (testAvailable == 0)
                    {
                        System.Console.WriteLine("Nema zaliha!");
                    }
                    else
                        break;
                }
                else
                {
                    System.Console.WriteLine("Pogresan unos!");
                }
            }
            Product product = DataStore.Products[choice - 1];
            int productAvailable = product.StockQuantity - orderItems.Where(x => x.Product == product).Sum(x => x.Quantity);
            int productCount;
            while (true)
            {
                System.Console.Write($"Unesi kolicinu proizvoda (1-{productAvailable}): ");
                int.TryParse(Console.ReadLine(), out productCount);
                if (productCount > 0 && productCount <= productAvailable)
                {
                    orderItems.Add(new OrderItem(product, productCount));
                    break;
                }
                else
                {
                    System.Console.WriteLine("Pogresan unos!");
                }
            }
            System.Console.WriteLine("Zelis li dodati jos proizvoda(y/n)?");
            if (!(Console.ReadLine()?.Trim().ToLower() == "y"))
            {
                isRunning = false;
            }
        }
        Order newOrder = new Order(customer, orderItems);
        System.Console.WriteLine(newOrder);
        System.Console.WriteLine("Zelis li potvrditi narudzbu(y/n)?");
        if (!(Console.ReadLine()?.Trim().ToLower() == "y"))
        {
            System.Console.WriteLine("Narudzba otkazana!");
        }
        else
        {
            foreach (var item in orderItems)
            {
                item.Product.UpdateStockQuantity(item.Quantity);
            }
            DataStore.Orders.Add(newOrder);
            System.Console.WriteLine("Narudzba uspjesno obavljena!");
        }
        Console.WriteLine("Pritisni bilo koju tipku...");
        Console.ReadKey();
    }
}