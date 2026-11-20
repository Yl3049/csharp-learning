List<string> cart = new List<string>();
cart.Add("电脑");
cart.Add("键盘");
cart.Add("杯子");
cart.Add("手机");
cart.Add("台灯");

for (int i = 0; i < cart.Count; i++)
{
    Console.WriteLine($"{i + 1}. {cart[i]}");
}
cart.Remove("杯子");
for (int i = 0; i < cart.Count; i++)
{
    Console.WriteLine($"{i + 1}. {cart[i]}");
}