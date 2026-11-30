using tyuiu.cources.programming.interfaces.Sprint2;

namespace Tyuiu.ShahurinRA.Sprint2.Task2.V27.Lib;

public class DataService : ISprint2Task2V27
{
    public bool CheckDotInShadedArea(int x, int y)
    {
        return y switch
        {
            3 or 4 => x is >= 3 and <= 5 or 9,
            5 => x is >= 3 and <= 9,
            6 => x == 3 || x is >= 6 and <= 9 || x == 14,
            7 => x is >= 6 and <= 9 || x == 14,
            8 => x is >= 6 and <= 14,
            9 or 10 => x is >= 6 and <= 12,
            11 => x is >= 3 and <= 6 or >= 9 and <= 12,
            12 => x is >= 9 and <= 12,
            13 => x is >= 10 and <= 12,
            _ => false
        };
    }
}
