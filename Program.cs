
Console.WriteLine("Введите а");
double a = Convert.ToDouble(Console.ReadLine());
Console.WriteLine("Введите b");
double b = Convert.ToDouble(Console.ReadLine());
Console.WriteLine("Введите c");
double c = Convert.ToDouble(Console.ReadLine());
Console.WriteLine("Введите d");
double d = Convert.ToDouble(Console.ReadLine());
double s = 0;
double i = c;
if (a <= b && b <= c && c <= d)
{
    while (i >= c && i <= d)
    {

        s += i;
        i += 2;

    }
    Console.WriteLine(s);
}
else
{
    Console.WriteLine("Некорректные числа");
}