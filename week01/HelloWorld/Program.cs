Console.Write("请输入库存数量: ");
string text = Console.ReadLine();
int stock = int.Parse(text);
if (stock<50)
{Console.WriteLine("偏低");}
else if(stock<10)
{Console.WriteLine("紧急补货");}
else
{Console.WriteLine("正常");}