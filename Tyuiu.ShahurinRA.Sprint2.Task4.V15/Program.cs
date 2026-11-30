using System.Globalization;
using Tyuiu.ShahurinRA.Sprint2.Task4.V15.Lib;

namespace Tyuiu.ShahurinRA.Sprint2.Task4.V15;

internal class Program
{
    private static void Main()
    {
        Console.Title = "Спринт #2 | Выполнил: Шахурин Р. А. | ИБКСб-26-1";
        Console.WriteLine("***************************************************************************");
        Console.WriteLine("* Спринт #2 | Тема: Тернарный оператор | Задание #2.4 | Вариант 15        *");
        Console.WriteLine("* Выполнил: Шахурин Роман Алексеевич | ИБКСб-26-1                         *");
        Console.WriteLine("***************************************************************************");
        double x = ReadDouble("Введите X: ");
        double y = ReadDouble("Введите Y: ");
        Console.WriteLine($"Z = {new DataService().Calculate(x, y).ToString("F3", CultureInfo.CurrentCulture)}");
    }

    private static double ReadDouble(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();
            if (double.TryParse(input, NumberStyles.Float, CultureInfo.CurrentCulture, out double value)
                || double.TryParse(input, NumberStyles.Float, CultureInfo.InvariantCulture, out value)) return value;
            Console.WriteLine("Некорректное число.");
        }
    }
}
