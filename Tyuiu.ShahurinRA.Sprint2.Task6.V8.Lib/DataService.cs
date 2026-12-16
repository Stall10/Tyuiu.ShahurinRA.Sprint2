using System.Globalization;
using tyuiu.cources.programming.interfaces.Sprint2;

namespace Tyuiu.ShahurinRA.Sprint2.Task6.V8.Lib;

public class DataService : ISprint2Task6V8
{
    public string FindDateOfPreviousDay(int m, int n)
    {
        if (n is < 1 or > 12) throw new ArgumentOutOfRangeException(nameof(n), "Месяц должен быть от 1 до 12.");
        if (m < 1 || m > DateTime.DaysInMonth(2025, n))
            throw new ArgumentOutOfRangeException(nameof(m), "Число не соответствует месяцу.");

        DateTime previous = new DateTime(2025, n, m).AddDays(-1);
        return previous.ToString("dd.MM", CultureInfo.InvariantCulture);
    }
}
