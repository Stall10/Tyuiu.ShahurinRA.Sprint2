using Tyuiu.ShahurinRA.Sprint2.Task5.V3.Lib;

namespace Tyuiu.ShahurinRA.Sprint2.Task5.V3;

internal class Program
{
    private static void Main()
    {
        Console.Title = "Спринт #2 | Выполнил: Шахурин Р. А. | ИБКСб-26-1";
        Console.WriteLine("***************************************************************************");
        Console.WriteLine("* Спринт #2 | Тема: Оператор switch | Задание #2.5 | Вариант 3            *");
        Console.WriteLine("* Выполнил: Шахурин Роман Алексеевич | ИБКСб-26-1                         *");
        Console.WriteLine("***************************************************************************");
        Console.Write("Введите номер дня недели (1–7): ");
        if (int.TryParse(Console.ReadLine(), out int day))
            Console.WriteLine(new DataService().FindDayName(day));
        else
            Console.WriteLine("Ошибка: введите целое число.");
    }
}
