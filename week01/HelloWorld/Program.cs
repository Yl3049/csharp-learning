List<string> products = new List<string>();
bool running = true;

while(running)
{
    Console.WriteLine($"===== 商品清单 （共 {products.Count} 件） =====");
    Console.WriteLine("1. 查看清单");
    Console.WriteLine("2. 增加商品");
    Console.WriteLine("3. 删除商品");
    Console.WriteLine("4. 退出"); 
    Console.Write("请选择(1-4): ");

    string choice = Console.ReadLine();

    switch (choice)
    {
        case "1":
            if (products.Count == 0)
            {
                Console.WriteLine("清单是空的");
            }
            else
            {
                for(int i = 0; i < products.Count; i++)
                {
                    Console.WriteLine($"{i+1}. {products[i]}");
                }
            }
            break;
        case "2":
            Console.Write("请输入商品名: ");
            string name = Console.ReadLine();
            products.Add(name);
            Console.WriteLine($"已添加: {name}");
            break;
        case "3":
            if (products.Count == 0)
            {
                Console.WriteLine("清单是空的，没有可删除的商品");
                break;
            }
            for(int i = 0; i < products.Count; i++)
            {
                Console.WriteLine($"{i+1}. {products[i]}");
            }
            Console.Write("请输入要删除的序号: ");
            int index = int.Parse(Console.ReadLine());
            if (index < 1 || index > products.Count)
            {
                Console.WriteLine("序号不存在");
            } 
            else 
            {
                string removed = products[index - 1];
                products.RemoveAt(index - 1);
                Console.WriteLine($"已删除：{removed}");
            }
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