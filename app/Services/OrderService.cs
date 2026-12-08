using app.Data;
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
}