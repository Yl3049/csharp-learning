List<Product> products = new List<Product>();

products.Add(new Product("苹果", 12.5m, 10));
products.Add(new FoodProduct("酸奶", 9.9m, 5, 7));
products.Add(new DrinkProduct("橙汁", 6.5m, 12, 500));

foreach (Product p in products)
{
    Console.WriteLine(p.Describe());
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

    public virtual string Describe()
    {
        return $"{Name}，单价 {Price} 元，库存 {Stock}";
    }
}

class FoodProduct : Product
{
    private int expireDays;
    public int ExpireDays
    {
        get { return expireDays; }
        set
        {
            if (value <= 0)
            {
                return;
            }
            expireDays = value;
        }
    }

    public FoodProduct(string name, decimal price, int stock, int expireDays)
        : base(name, price, stock)
    {
        ExpireDays = expireDays;
    }

    public override string Describe()
    {
        return base.Describe() + $"，保质期 {ExpireDays} 天";
    }
}

class DrinkProduct : Product
{
    private int volume;
    public int Volume
    {
        get { return volume; }
        set
        {
            if (value <= 0)
            {
                return;
            }
            volume = value;
        }
    }

    public DrinkProduct(string name, decimal price, int stock, int volume)
        : base(name, price, stock)
    {
        Volume = volume;
    }

    public override string Describe()
    {
        return base.Describe() + $"，容量 {Volume} ml";
    }
}
