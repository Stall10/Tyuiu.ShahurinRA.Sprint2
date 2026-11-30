using Tyuiu.ShahurinRA.Sprint2.Task1.V4.Lib;

namespace Tyuiu.ShahurinRA.Sprint2.Task1.V4;

internal class Program
{
    private static void Main()
    {
        Console.Title = "Спринт #2 | Выполнил: Шахурин Р. А. | ИБКСб-26-1";
        Console.WriteLine("***************************************************************************");
        Console.WriteLine("* Спринт #2 | Тема: Логические операции | Задание #2.1 | Вариант 4        *");
        Console.WriteLine("* Выполнил: Шахурин Роман Алексеевич | ИБКСб-26-1                         *");
        Console.WriteLine("***************************************************************************");
        Console.WriteLine("* Результат для A=175, B=176, C=414, D=414:                               *");
        var result = new DataService().GetLogicOperations(175, 176, 414, 414);
        Console.WriteLine("* " + string.Join(", ", result.Select(value => value ? "True" : "False")));
    }
}
