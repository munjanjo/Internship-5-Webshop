using app.Models;
namespace app.Data;

public static class SeedData
{
    public static void Seed()
    {
        DataStore.Products.Add(new Product("Tipkovnica K1", Category.Periferija, 49.99m, 12));
        DataStore.Products.Add(new Product("Mis M3", Category.Periferija, 24.99m, 30));
        DataStore.Products.Add(new Product("Monitor 27\"", Category.Elektronika, 229.00m, 5));
        DataStore.Products.Add(new Product("Slusalice H2", Category.Elektronika, 59.90m, 8));
        DataStore.Products.Add(new Product("Antivirus 1god", Category.Software, 29.99m, 100));
        DataStore.Products.Add(new Product("Podloga za mis", Category.Ostalo, 9.99m, 40));
    }
}