using app.Data;
using app.Services;
namespace app.Menus;

public static class OrderMenu
{
    public static void Show()
    {
        var running = true;

        while (running)
        {
            Console.Clear();
            Console.WriteLine("1 - Prikaz svih narudzbi");
            Console.WriteLine("2 - Nova narudzba");
            Console.WriteLine("3 - Promjena statusa narudzbe");
            Console.WriteLine("4 - Povratak na prethodni izbornik");
            Console.Write("Odabir: ");

            var choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    OrderService.PrintAllOrders();
                    break;
                case "2":
                    OrderService.AddNewOrder();
                    break;
                case "3":
                    OrderService.ChangeOrderStatus();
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