using tyuiu.cources.programming.interfaces.Sprint2;

namespace Tyuiu.ShahurinRA.Sprint2.Task1.V4.Lib;

public class DataService : ISprint2Task1V4
{
    public bool[] GetLogicOperations(int a, int b, int c, int d)
    {
        return
        [
            (a == b) & (c == d),
            !(a != b || c != d),
            (a < b) && (c < d),
            (a > b) || (c < d),
            (a <= b) ^ (c > d),
            (a >= b) & (c < d)
        ];
    }
}
