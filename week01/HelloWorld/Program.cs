List<string> products = new List<string>();
bool running = true;
while (running)
{
    ShowMenu(products.Count);

    string choice = Console.ReadLine();

    switch (choice)
    {
        case "1":
            ShowAllProducts(products);
            break;
        case "2":
            AddProduct(products);
            break;
        case "3":
            DeleteProduct(products);
            break;
        case "4":
            Console.WriteLine("再见");
            running = false;
            break;
        default:
            Console.WriteLine("无效的选择");
            break;
    }
}

void ShowProducts(List<string> products)
{
    for (int i = 0; i < products.Count; i++)
    {
        Console.WriteLine($"{i + 1}. {products[i]}");
    }
}

void ShowMenu(int count)
{
    Console.WriteLine($"===== 商品清单（共 {count} 件）=====");
    Console.WriteLine("1. 查看清单");
    Console.WriteLine("2. 增加商品");
    Console.WriteLine("3. 删除商品");
    Console.WriteLine("4. 退出");
    Console.Write("请选择(1-4)：");
}

string AskProductName()
{
    Console.Write("请输入商品：");
    return Console.ReadLine();
}

int ReadInt(string prompt)
{
    Console.Write(prompt);
    return int.Parse(Console.ReadLine());
}

void DeleteProduct(List<string> products)
{
    if (products.Count == 0)
    {
        Console.WriteLine("清单是空的，无可删除商品");
        return;
    }

    ShowProducts(products);
    int number = ReadInt("请输入要删除的商品编号：");

    if (number < 1 || number > products.Count)
    {
        Console.WriteLine("序号不存在");
        return; 
    }

    string removed = products[number - 1];
    products.RemoveAt(number - 1);
    Console.WriteLine($"已删除：{removed}");
}

void ShowAllProducts(List<string> products)
{
    if (products.Count == 0)
    {
        Console.WriteLine("清单是空的");
        return;
    }

    ShowProducts(products);
}

void AddProduct(List<string> products)
{
    string name = AskProductName();
    products.Add(name);
    Console.WriteLine($"已添加：{name}");
}