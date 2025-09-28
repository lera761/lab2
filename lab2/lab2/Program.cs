using System.Diagnostics.CodeAnalysis;

Console.WriteLine("Введите трехзначное число");
int n = Convert.ToInt32(Console.ReadLine());
if (n < 100 || n > 999)
{
    Console.WriteLine("Ошибка:число должно быть трехзначным");
}

else
{
    int a1 = n / 100;
    int a2 = (n / 10) % 10;
    int a3 = n % 10;
    int sum = a1 + a2 + a3;
    int kwadrat = n * n;
    int cube = sum * sum * sum;
    if (kwadrat == cube)
    {
        Console.WriteLine("Да,квадрат числа равен кубу суммы его цифр");
    }
    else
    {
        Console.WriteLine("Нет,квадрат числа  не равен кубу суммы его цифр");
    }
}