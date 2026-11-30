using System.Globalization;
using Tyuiu.ShahurinRA.Sprint2.Task7.V13.Lib;

namespace Tyuiu.ShahurinRA.Sprint2.Task7.V13
{
    internal class Program
    {
        private static void Main()
        {
            Console.Title = "Спринт #2 | Выполнил: Шахурин Р. А. | ИБКСб-26-1";

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #2: Алгоритмы разветвляющейся структуры                          *");
            Console.WriteLine("* Тема: Добавление к решению итоговых проектов по спринту                 *");
            Console.WriteLine("* Задание #2.7 | Вариант 13                                               *");
            Console.WriteLine("* Выполнил: Шахурин Роман Алексеевич | ИБКСб-26-1                         *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                               *");
            Console.WriteLine("* Определить, находится ли точка (X, Y) в заштрихованной области.         *");
            Console.WriteLine("* Границы области: y = 1, y = x - 1 и x² + y² = 1.                        *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine();

            double x = ReadDouble("Введите X: ");
            double y = ReadDouble("Введите Y: ");

            var service = new DataService();
            bool isInside = service.CheckDotInShadedArea(x, y);

            Console.WriteLine();
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                             *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine($"Точка ({x}; {y}) {(isInside ? "находится" : "не находится")} в заштрихованной области.");
        }

        private static double ReadDouble(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine();
                if (double.TryParse(input, NumberStyles.Float, CultureInfo.CurrentCulture, out double value)
                    || double.TryParse(input, NumberStyles.Float, CultureInfo.InvariantCulture, out value))
                {
                    return value;
                }

                Console.WriteLine("Ошибка: введите вещественное число.");
            }
        }
    }
}
