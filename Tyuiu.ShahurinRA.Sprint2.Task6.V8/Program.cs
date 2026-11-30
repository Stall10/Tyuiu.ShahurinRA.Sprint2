using Tyuiu.ShahurinRA.Sprint2.Task6.V8.Lib;

namespace Tyuiu.ShahurinRA.Sprint2.Task6.V8;

internal class Program
{
    private static void Main()
    {
        Console.Title = "Спринт #2 | Выполнил: Шахурин Р. А. | ИБКСб-26-1";
        Console.WriteLine("***************************************************************************");
        Console.WriteLine("* Спринт #2 | Тема: Результат из switch | Задание #2.6 | Вариант 8        *");
        Console.WriteLine("* Выполнил: Шахурин Роман Алексеевич | ИБКСб-26-1                         *");
        Console.WriteLine("***************************************************************************");
        int day = ReadInt("Введите число месяца m: ");
        int month = ReadInt("Введите номер месяца n: ");
        try
        {
            Console.WriteLine("Дата предыдущего дня: " + new DataService().FindDateOfPreviousDay(day, month));
        }
        catch (ArgumentOutOfRangeException ex)
        {
            Console.WriteLine(ex.Message);
        }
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
