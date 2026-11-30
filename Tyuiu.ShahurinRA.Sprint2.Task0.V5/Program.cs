using Tyuiu.ShahurinRA.Sprint2.Task0.V5.Lib;

namespace Tyuiu.ShahurinRA.Sprint2.Task0.V5;

internal class Program
{
    private static void Main()
    {
        Console.Title = "Спринт #2 | Выполнил: Шахурин Р. А. | ИБКСб-26-1";
        Console.WriteLine("***************************************************************************");
        Console.WriteLine("* Спринт #2 | Тема: Операции сравнения | Задание #2.0 | Вариант 5         *");
        Console.WriteLine("* Выполнил: Шахурин Роман Алексеевич | ИБКСб-26-1                         *");
        Console.WriteLine("***************************************************************************");
        Console.WriteLine("* Сформировать массив результатов операций сравнения для X = 105, Y = 223.*");
        Console.WriteLine("***************************************************************************\n");
        var result = new DataService().GetCompareOperations(105, 223);
        Console.WriteLine("* РЕЗУЛЬТАТ: " + string.Join(", ", result.Select(value => value ? "True" : "False")));
    }
}
