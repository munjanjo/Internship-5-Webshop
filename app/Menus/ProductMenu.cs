using app.Data;
using app.Services;
namespace app.Menus;

public static class ProductMenu
{
    public static void Show()
    {
        var running = true;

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
                    ProductService.PrintAllProducts();
                    break;
                case "2":
                    ProductService.AddNewProduct();
                    break;
                case "3":
                    ProductSearchMenu();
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
    public static void ProductSearchMenu()
    {
        var running = true;

        while (running)
        {
            Console.Clear();
            Console.WriteLine("1 - Pretraga po nazivu");
            Console.WriteLine("2 - Pretraga po kategoriji");
            Console.WriteLine("3 - Povratak na prethodni izbornik");
            Console.Write("Odabir: ");

            var choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    ProductService.SearchByName();
                    break;
                case "2":
                    ProductService.SearchByCategory();
                    break;

                case "3":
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