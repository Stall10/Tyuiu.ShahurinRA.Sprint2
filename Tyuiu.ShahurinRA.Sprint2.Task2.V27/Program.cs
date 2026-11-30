using Tyuiu.ShahurinRA.Sprint2.Task2.V27.Lib;

namespace Tyuiu.ShahurinRA.Sprint2.Task2.V27;

internal class Program
{
    private static void Main()
    {
        Console.Title = "Спринт #2 | Выполнил: Шахурин Р. А. | ИБКСб-26-1";
        Console.WriteLine("***************************************************************************");
        Console.WriteLine("* Спринт #2 | Тема: Оператор if | Задание #2.2 | Вариант 27               *");
        Console.WriteLine("* Выполнил: Шахурин Роман Алексеевич | ИБКСб-26-1                         *");
        Console.WriteLine("***************************************************************************");
        Console.WriteLine("* Проверьте, попадает ли целочисленная точка (X, Y) в сетку.              *");
        Console.WriteLine("***************************************************************************");
        int x = ReadInt("Введите X: ");
        int y = ReadInt("Введите Y: ");
        bool inside = new DataService().CheckDotInShadedArea(x, y);
        Console.WriteLine($"Точка ({x}; {y}) {(inside ? "находится" : "не находится")} в заштрихованной области.");
    }

    private static int ReadInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            if (int.TryParse(Console.ReadLine(), out int value)) return value;
            Console.WriteLine("Ошибка: введите целое число.");
        }
    }
}
