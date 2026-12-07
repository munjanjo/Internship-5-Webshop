using app.Data;
using app.Services;
namespace app.Menus;

public static class ProductMenu
{
    public static void Show()
    {
        var running = true;
        ProductService productService = new ProductService();

        while (running)
        {
            Console.Clear();
            Console.WriteLine("1 - Prikaz svih proizvoda");
            Console.WriteLine("2 - Dodavanje proizvoda");
            Console.WriteLine("3 - Pretrazivanje proizvoda");
            Console.WriteLine("4 - Povratak na prethodni izbornik");
            Console.Write("Odabir: ");

            var choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    productService.PrintAllProducts();
                    break;
                case "2":
                    productService.AddNewProduct();
                    break;
                case "3":

                    break;
                case "4":
                    running = false;
                    break;
                default:
                    Console.WriteLine("Pogresan unos. Pritisni bilo koju tipku...");
                    Console.ReadKey();
                    break;
            }
        }
    }
}