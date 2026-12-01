List<Product> products = new List<Product>();

products.Add(new Product("苹果", 12.5m, 10));
products.Add(new Product("香蕉", 8m, 25));
products.Add(new Product("牛奶", 6.5m, 3));

foreach (Product p in products)
{
    Console.WriteLine($"{p.Name}, 单价 {p.Price} 元, 库存 {p.Stock}");
}

decimal total = 0;
foreach (Product p in products)
{
    total += p.Price * p.Stock;
}
Console.WriteLine($"库存总金额：{total} 元");

class Product
{
    private decimal price;

    public decimal Price
    {
        get { return price; }
        set
        {
            if (value < 0)
            {
                return;
            }
            price = value;
        }
    }
    private string name;
    public string Name
    {
        get { return name; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return;
            }
            name = value;
        }
    }

    private int stock;
    public int Stock
    {
        get { return stock; }
        set
        {
            if (value < 0)
            {
                return;
            }
            stock = value;
        }
    }

    public Product(string name, decimal price, int stock)
    {
        Name = name;
        Price = price;
        Stock = stock;
    }
}
