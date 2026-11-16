Console.Write("请选择操作(1=新增 2=查看 3=删除): ");
string choice = Console.ReadLine();

switch (choice)
{
    case "1":
        Console.WriteLine("执行：新增商品");
        break;
    case "2":
        Console.WriteLine("执行：查看清单");
        break;
    case "3":
        Console.WriteLine("执行：删除商品");
        break;
    default:
        Console.WriteLine("无效的选择");
        break;
}
Console.WriteLine("程序结束");