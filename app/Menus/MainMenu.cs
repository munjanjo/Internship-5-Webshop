namespace app.Menus;

public static class MainMenu
{
    public static void Show()
    {
        var running = true;

        while (running)
        {
            Console.Clear();
            Console.WriteLine("1 - Proizvodi");
            Console.WriteLine("2 - Narudzbe");
            Console.WriteLine("3 - Izlaz iz programa");
            Console.Write("Odabir: ");

            var choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    ProductMenu.Show();
                    break;
                case "2":
                    OrderMenu.Show();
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