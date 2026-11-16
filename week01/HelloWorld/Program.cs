Console.Write("请输入单价: ");
string input = Console.ReadLine();
decimal price = decimal.Parse(input);
Console.Write("请输入数量: ");
string input2 = Console.ReadLine();
int qty =int.Parse(input2);
decimal total = price * qty;
Console.WriteLine($"单价{price}元,数量{qty}件,总价{total}元");
