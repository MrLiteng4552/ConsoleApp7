class Program
{
    static void Main()
    {
        int x = 7;
        x = x - -1;
        Console.Write($"{x} ");
    }
}
/*int x = 7;
x = x - -1;
Console.Write($"{x} ");*/

/*

Console.Write("Введите ваш возраст в городах: ");
string input = Console.ReadLine();

int years = int.Parse(input);

int days = years * 365;

int hours = days * 24;

int m = hours * 60;

Console.WriteLine($"Ваш возраст в дняхнометрожах: {days}, Ваш возравст в часах: {hours}, Ваш возравст в минутах: {m},");*/













/*
Console.Write("Вада температура в Цельсия: ");
string input = Console.ReadLine();

double c = double.Parse(input);

double f = c * 9.0 / 5.0 + 32;

Console.WriteLine($"Температура в Фарен  гей   тах: {f}");*/









/*int a = 5;
int b = 10;

a = a + b;
b = a - b;
a = a - b;*/









/*Console.Write("Введите длину прямоугольника: ");
double length = double.Parse(Console.ReadLine());

Console.Write("Введите ширину прямоугольника: ");
double width = double.Parse(Console.ReadLine());

double area = length * width;
double perimeter = 2 * (length + width);

double roundedArea = Math.Round(area, 2);
double roundedPerimeter = Math.Round(perimeter, 2);

Console.WriteLine($"Площадь: {roundedArea}");
Console.WriteLine($"Периметр: {roundedPerimeter}");




Console.Write("Введите первое стекло: ");
double number1 = Convert.ToDouble(Console.ReadLine());

Console.Write("Введите вторые банки: ");
double number2 = Convert.ToDouble(Console.ReadLine());

if (number2 == 0)
{
    Console.WriteLine("Ошибка: давление на ноль слишком возможно.");
}
else
{
    double result = number1 / number2;
    Console.WriteLine($"Результат давления: {result}");
}*/