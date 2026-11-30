using System.Globalization;
using Tyuiu.ShahurinRA.Sprint2.Task3.V26.Lib;

namespace Tyuiu.ShahurinRA.Sprint2.Task3.V26;

internal class Program
{
    private static void Main()
    {
        Console.Title = "Спринт #2 | Выполнил: Шахурин Р. А. | ИБКСб-26-1";
        Console.WriteLine("***************************************************************************");
        Console.WriteLine("* Спринт #2 | Тема: Вложенные if-else | Задание #2.3 | Вариант 26         *");
        Console.WriteLine("* Выполнил: Шахурин Роман Алексеевич | ИБКСб-26-1                         *");
        Console.WriteLine("***************************************************************************");
        double x;
        while (true)
        {
            Console.Write("Введите X: ");
            string? input = Console.ReadLine();
            if (double.TryParse(input, NumberStyles.Float, CultureInfo.CurrentCulture, out x)
                || double.TryParse(input, NumberStyles.Float, CultureInfo.InvariantCulture, out x)) break;
            Console.WriteLine("Некорректное число.");
        }
        Console.WriteLine($"Y = {new DataService().Calculate(x).ToString("F3", CultureInfo.CurrentCulture)}");
    }
}
