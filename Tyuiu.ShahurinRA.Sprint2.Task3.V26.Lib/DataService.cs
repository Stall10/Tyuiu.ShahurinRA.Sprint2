using tyuiu.cources.programming.interfaces.Sprint2;

namespace Tyuiu.ShahurinRA.Sprint2.Task3.V26.Lib;

public class DataService : ISprint2Task3V26
{
    public double Calculate(double x)
    {
        double result;
        if (x > 0)
        {
            result = x + Math.Pow((x + 1) / Math.Cos(x * x), x);
        }
        else if (x == 0)
        {
            result = (15 + x) / (9 - Math.Sin(x * x));
        }
        else if (x > -30)
        {
            result = Math.Pow(Math.Sin(x * x * x) / (x + 5), x);
        }
        else
        {
            result = x + 7 * x - 1 / x;
        }

        return Math.Round(result, 3);
    }
}
