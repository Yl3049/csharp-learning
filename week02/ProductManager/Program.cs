using System.Net.Http.Headers;
using System.Reflection.Metadata.Ecma335;
using System.Runtime.CompilerServices;

List<Product> products = new List<Product>();

products.Add(new Product("苹果", 12.5m, 10));
products.Add(new Product("香蕉", 8m, 25));
products.Add(new FoodProduct("面包", 15m, 5, new DateTime(2026, 12, 20)));
products.Add(new DrinkProduct("可乐", 3.5m, 100,330));

foreach (Product p in products)
{
    Console.Write($"{p.Name}, 单价 {p.Price} 元, 库存 {p.Stock}");

    if (p is FoodProduct food)
    {
        Console.Write($", 保质期 {food.ExpireDate:yyyy-MM-dd}");
    }
    else if (p is DrinkProduct drink)
    {
        Console.Write($", 容量 {drink.Volume} 毫升");
    }

    Console.WriteLine();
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
        get
        {
            return price;
        }
        set
        {
            if (value < 0)
            {
                return;
            }
            price = value;
        }

    }
    private string name = "";

    public String Name
    {
        get
        {
            return name;
        }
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
        get
        {
            return stock;
        }
        set
        {
            if (value <= 0)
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

class FoodProduct : Product
{
    private DateTime expireDate;

    public DateTime ExpireDate
    {
        get
        {
            return expireDate;
        }
        set
        {
            if (value < DateTime.Today)
            {
                return;
            }
            expireDate = value;
        }
    }

    public FoodProduct(string name, decimal price, int stock, DateTime expireDate)
        :base(name, price, stock)
    {
        ExpireDate = expireDate;
    }
}

class DrinkProduct : Product
{
    private int volume;

    public int Volume
    {
        get
        {
            return volume;
        }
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
        :base(name, price, stock)
    {
        Volume = volume;
    }
}
