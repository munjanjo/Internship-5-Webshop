using app.Models;

namespace app.Data;

public static class DataStore
{
    public static List<Product> Products { get; } = new();
    public static List<Order> Orders { get; } = new();
    public static List<Customer> Customers { get; } = new();
}