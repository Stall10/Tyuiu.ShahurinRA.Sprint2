using tyuiu.cources.programming.interfaces.Sprint2;

namespace Tyuiu.ShahurinRA.Sprint2.Task7.V13.Lib
{
    public class DataService : ISprint2Task7V13
    {
        public bool CheckDotInShadedArea(double x, double y)
        {
            // Область ограничена правой полуокружностью x² + y² = 1,
            // прямой y = x - 1 и прямой y = 1.
            if (y < -1 || y > 1)
            {
                return false;
            }

            double circleBoundaryX = Math.Sqrt(Math.Max(0, 1 - y * y));
            double lineBoundaryX = y + 1;

            return x >= Math.Min(circleBoundaryX, lineBoundaryX)
                && x <= Math.Max(circleBoundaryX, lineBoundaryX);
        }
    }
}
