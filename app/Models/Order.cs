namespace app.Models;

public class Order
{
    public Guid Id { get; }
    public Customer Customer { get; private set; }
    public List<OrderItem> Items { get; private set; }
    public DateTime PurchaseDate { get; private set; }
    public OrderStatus Status { get; set; }

    public Order(Customer customer, List<OrderItem> items)
    {
        Id = Guid.NewGuid();
        Customer = customer;
        Items = items;
        PurchaseDate = DateTime.Now;
        Status = OrderStatus.U_obradi;
    }

    public decimal TotalPrice => Items.Sum(i => i.Product.Price * i.Quantity);

    public override string ToString() =>
        $"[{Id}] {Customer.FirstName} {Customer.LastName} | {Items.Count} stavke | {TotalPrice} EUR | {PurchaseDate:yyyy-MM-dd} | {Status}";
}