namespace app.Models;

public class Product
{
    public Guid Id { get; }
    public string Name { get; private set; }
    public Category Category { get; private set; }
    public decimal Price { get; private set; }
    public int StockQuantity { get; private set; }

    public Product(string name, Category category, decimal price, int stockQuantity)
    {
        Id = Guid.NewGuid();
        Name = name;
        Category = category;
        Price = price;
        StockQuantity = stockQuantity;
    }
    public void UpdateStockQuantity(int numberOfItems)
    {
        StockQuantity -= numberOfItems;
    }
    public override string ToString() =>
        $"[{Id}] {Name} | {Category} | {Price} EUR | na stanju: {StockQuantity}";
}