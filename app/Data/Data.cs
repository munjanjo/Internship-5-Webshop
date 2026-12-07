using app.Models;

namespace app.Data;

public static class DataStore
{
    public static List<Product> Products { get; } = new();
}