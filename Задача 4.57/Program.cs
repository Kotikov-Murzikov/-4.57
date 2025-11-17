
Console.Write("Введите число a: ");
double a = Convert.ToDouble(Console.ReadLine());
Console.Write("Введите число b: ");
double b = Convert.ToDouble(Console.ReadLine());
Console.Write("Введите число c: ");
double c = Convert.ToDouble(Console.ReadLine());
Console.Write("Введите число d: ");
double d = Convert.ToDouble(Console.ReadLine());

double i;
i = a % b;

if (i == c || i == d)
{
    Console.WriteLine($"Одно из чисел остаток.");
}
else
{
    Console.WriteLine($"Другое.");
}