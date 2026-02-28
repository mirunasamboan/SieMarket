public class OrderItem
{
    public string ProductName { get; set; }
    public int Quantity { get; set; }
    public decimal Price { get; set; }
    public OrderItem() { }
    public OrderItem(string name, int quantity, decimal price)
    {
        ProductName = name;
        Quantity = quantity;
        Price = price;
    }
    public decimal GetSubtotal()
    {
        return Quantity * Price;
    }
}