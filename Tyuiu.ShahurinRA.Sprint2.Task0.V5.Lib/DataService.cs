using tyuiu.cources.programming.interfaces.Sprint2;

namespace Tyuiu.ShahurinRA.Sprint2.Task0.V5.Lib;

public class DataService : ISprint2Task0V5
{
    public bool[] GetCompareOperations(int x, int y)
    {
        return
        [
            x == y,
            x != y,
            x < y,
            x + 120 > y,
            x <= y - 120,
            x + 120 >= y
        ];
    }
}
