using app.Data;
using app.Models;
using Microsoft.VisualBasic;
namespace app.Services;

public class ProductService
{
    public void PrintAllProducts()
    {
        foreach (var product in DataStore.Products)
        {
            System.Console.WriteLine(product);
        }
        Console.WriteLine("Pritisni bilo koju tipku...");
        Console.ReadKey();
    }
    public void AddNewProduct()
    {
        Console.Write("Unesi naziv: ");
        string? name = Console.ReadLine()?.Trim();
        while (string.IsNullOrEmpty(name))
        {
            Console.Write("Naziv ne smije biti prazan! Pokusaj ponovo: ");
            name = Console.ReadLine()?.Trim();
        }

        foreach (var c in Enum.GetValues<Category>())
        {
            Console.WriteLine($"{(int)c + 1} - {c}");
        }
        Console.Write("Odaberi kategoriju: ");
        int number;
        while (!int.TryParse(Console.ReadLine(), out number) || !Enum.IsDefined(typeof(Category), number - 1))
        {
            Console.Write("Pogresan odabir kategorije! Pokusaj ponovo: ");
        }
        Category category = (Category)(number - 1);

        Console.Write("Unesi cijenu (EUR): ");
        decimal price;
        while (!decimal.TryParse(Console.ReadLine(), out price) || price <= 0)
        {
            Console.Write("Pogresan unos! Pokusaj ponovo: ");
        }

        Console.Write("Unesi kolicinu na stanju: ");
        int stockQuantity;
        while (!int.TryParse(Console.ReadLine(), out stockQuantity) || stockQuantity < 0)
        {
            Console.Write("Pogresan unos! Pokusaj ponovo: ");
        }

        Product product = new Product(name, category, price, stockQuantity);
        System.Console.WriteLine(product + "| Zelite li spremiti ovaj produkt (y/n)?");
        if (Console.ReadLine()?.Trim().ToLower() == "y")
        {
            DataStore.Products.Add(product);
            Console.WriteLine("Proizvod spremljen.");
        }
        else
        {
            System.Console.WriteLine("Otkazano!");
        }
        Console.WriteLine("Pritisni bilo koju tipku...");
        Console.ReadKey();
    }

}
